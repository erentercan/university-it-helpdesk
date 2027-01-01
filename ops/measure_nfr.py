#!/usr/bin/env python3
"""Private synthetic-data NFR measurement; no external service or existing DB."""
import contextlib
import json
import math
import os
import pathlib
import platform
import socket
import subprocess
import tempfile
import time
import urllib.error
import urllib.request

ROOT = pathlib.Path(__file__).resolve().parents[1]
DLL = ROOT / "src/HelpDesk.Web/bin/Release/net10.0/HelpDesk.Web.dll"

def call(base, path, method="GET", data=None):
    request = urllib.request.Request(base + path, method=method,
        data=None if data is None else json.dumps(data).encode(),
        headers={"Content-Type": "application/json"})
    try:
        with urllib.request.urlopen(request, timeout=15) as response:
            return response.status, response.read()
    except urllib.error.HTTPError as response:
        return response.code, response.read()

@contextlib.contextmanager
def host(db, role=None):
    with socket.socket() as sock:
        sock.bind(("127.0.0.1", 0))
        port = sock.getsockname()[1]
    base = f"http://127.0.0.1:{port}"
    env = dict(os.environ)
    env.update(ASPNETCORE_ENVIRONMENT="Development", DOTNET_ENVIRONMENT="Development",
               HelpDesk__DatabasePath=str(db), Logging__LogLevel__Default="Warning")
    env.pop("HelpDesk__DemoRole", None)
    if role is not None:
        env["HelpDesk__DemoRole"] = role
    with tempfile.TemporaryFile() as log:
        proc = subprocess.Popen(["dotnet", str(DLL), "--urls", base],
            cwd=ROOT / "src/HelpDesk.Web", env=env, stdout=log, stderr=subprocess.STDOUT)
        try:
            for _ in range(150):
                if proc.poll() is not None:
                    log.seek(0)
                    raise RuntimeError(log.read().decode(errors="replace"))
                try:
                    if call(base, "/health")[0] == 200:
                        break
                except OSError:
                    pass
                time.sleep(.1)
            else:
                raise RuntimeError("App health did not become ready")
            yield base
        finally:
            proc.terminate()
            try:
                proc.wait(timeout=15)
            except subprocess.TimeoutExpired:
                proc.kill()
                proc.wait()
                raise RuntimeError("Application failed to stop cleanly")

def create(base, n):
    code, body = call(base, "/tickets", "POST", {
        "title": f"Synthetic ticket {n}", "description": "NFR lab only",
        "category": ["Network", "Hardware", "Software", "Account"][n % 4]})
    assert code == 201, (code, body)
    return json.loads(body)

def detail(base, ticket_id):
    code, body = call(base, "/tickets/" + ticket_id)
    assert code == 200, (code, body)
    return json.loads(body)

def change(base, ticket_id, action, value, expected):
    code, body = call(base, f"/tickets/{ticket_id}/{action}", "PUT",
                      {"value": value, "role": "Manager"})
    assert code == expected, (action, value, expected, code, body)

def main():
    print("Environment:", platform.platform(), "logical CPUs:", os.cpu_count(), flush=True)
    print("Revision:", subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=ROOT, text=True).strip(), flush=True)
    print(".NET:", subprocess.check_output(["dotnet", "--version"], text=True).strip(), flush=True)
    results = {}
    with tempfile.TemporaryDirectory(prefix="helpdesk-nfr-") as tmp:
        db = pathlib.Path(tmp) / "tickets.db"
        with host(db) as base:
            first = [create(base, n) for n in range(20)]
        with host(db) as base:
            matched = sum(detail(base, t["id"]) == t for t in first)
            results["NFR-02"] = {"matched": matched, "expected": 20, "pass": matched == 20}
            for n in range(20, 1000):
                create(base, n)
            results["NFR-01"] = {}
            for route in ("/Tickets", "/Dashboard"):
                for _ in range(10):
                    assert call(base, route)[0] == 200
                times = []
                for _ in range(100):
                    start = time.perf_counter()
                    code, _ = call(base, route)
                    times.append((time.perf_counter() - start) * 1000)
                    assert code == 200
                p95 = sorted(times)[math.ceil(.95 * len(times)) - 1]
                within = sum(t <= 500 for t in times)
                results["NFR-01"][route] = {"requests": 100, "within_500_ms": within,
                    "p95_ms": round(p95, 3), "pass": within >= 95}
        # Reuse the first two synthetic records, prepare staff-controlled states.
        with host(db, "Technician") as base:
            a, b = first[0]["id"], first[1]["id"]
            for ticket_id in (a, b):
                change(base, ticket_id, "assignment", "tech-01", 204)
            change(base, b, "status", "In Progress", 204)
            change(base, b, "status", "Resolved", 204)
            original = {a: detail(base, a), b: detail(base, b)}
        count = 0
        for role in (None, "Requester", "Unknown"):
            with host(db, role) as base:
                for ticket_id, action, value in ((a, "assignment", "tech-01"),
                    (a, "assignment", "tech-02"), (a, "status", "In Progress"),
                    (b, "status", "Closed")):
                    change(base, ticket_id, action, value, 403)
                    assert detail(base, ticket_id) == original[ticket_id]
                    count += 1
        results["NFR-03"] = {"forbidden_unchanged": count, "expected": 12, "pass": count == 12}
        results["NFR-04"] = {"status": "not measured; three first-time human participants required"}
    print(json.dumps(results, indent=2), flush=True)
    assert results["NFR-02"]["pass"] and results["NFR-03"]["pass"]
    # Hosted CI is not the agreed student-PC environment; performance is observational.
    print("NFR-01 hosted-runner measurement, not certification of the student-PC threshold.", flush=True)

if __name__ == "__main__":
    main()
