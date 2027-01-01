# Final demonstration — 15-minute runbook

Present in English. Use a private synthetic-data environment and the final verified revision, not a stale browser tab. Before presenting, record the release tag, exact SHA, CI result and image artifact. If a feature is only on a candidate branch, say so.

| Time | Presenter | Show |
| --- | --- | --- |
| 0:00–2:00 | Eren | Client problem, simulated stakeholder, five capabilities, bounded scope and CR-03 decision |
| 2:00–5:00 | Eren | Create two synthetic tickets; if CR-03 is integrated, make the older one Urgent, show it first and highlighted; show category/status filters and dashboard |
| 5:00–7:00 | Berke | Assign Open to tech-01, start, resolve, close using Development demo staff context. On a separate resolved ticket, demonstrate requester closure HTTP 403 with state unchanged; explain production restrictions |
| 7:00–10:00 | Hasan | Use-case/class and state model; trace SR-05 from old rule through revised test, implementation, UML and CI. Show actual Red/Green/Refactor commits, not just final tests |
| 10:00–12:00 | Berke | Successful integrated CI, TRX and versioned image; health and backup checksum failure/recovery evidence; independent Windows setup |
| 12:00–14:00 | Hasan | Kanban snapshots, WIP limits 2/1, throughput/cycle proxy and bottleneck; review-gate and model-alignment improvements |
| 14:00–15:00 | Eren | Report measured NFRs with conditions, exact outstanding limitations, evidence index and release revision |

## Setup and verification

Use [DEPLOYMENT.md](DEPLOYMENT.md) for the private Docker image or run the app locally with a **fresh temporary SQLite path**. Never delete or overwrite an existing volume for the demo. In PowerShell:

```powershell
git status --short
git rev-parse HEAD
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:HelpDesk__DemoRole = "Technician"
$env:HelpDesk__DatabasePath = Join-Path $env:TEMP ("helpdesk-demo-" + [guid]::NewGuid() + ".db")
dotnet run --project src/HelpDesk.Web --no-launch-profile --urls "http://127.0.0.1:18081"
```

Keep that PowerShell session for controlled restarts; use a separate terminal for requests. Open http://127.0.0.1:18081/CreateTicket and /Tickets or /Dashboard. Record a fresh synthetic GUID from a successful creation response. For workflow commands:

```powershell
$id = "<synthetic-guid>"
$base = "http://127.0.0.1:18081/tickets/$id"
Invoke-RestMethod -Method Put -Uri "$base/assignment" -ContentType application/json -Body '{"value":"tech-01"}'
Invoke-RestMethod -Method Put -Uri "$base/status" -ContentType application/json -Body '{"value":"In Progress"}'
Invoke-RestMethod -Method Put -Uri "$base/status" -ContentType application/json -Body '{"value":"Resolved"}'
Invoke-RestMethod -Uri $base
```

To demonstrate denial, stop the local host (Ctrl+C), set `$env:HelpDesk__DemoRole = "Requester"` in the same host terminal, restart against the same temporary file and try Closed. HTTP 403 is expected; inspect unchanged Resolved status. Restart as Technician for allowed closure. This is a rehearsal plan, not a claim of new execution. Existing observed acceptance is linked in [INTEGRATION-VERIFICATION.md](INTEGRATION-VERIFICATION.md).

## Individual defense prompts

Each member should answer in their own words, opening the exact linked commits/tests.

- Eren: Why validate before storage? Why isolate temporary DBs? How did the stakeholder change SR-05? What does the 97.67% scope exclude? What failed in controlled fault injection?
- Hasan: Why use a combined category/status filter and deterministic order? Which UML files changed for priority? Why is commit-to-close only a cycle-time proxy? What did the fifth-cycle test prove about UTC instants, ID tie-break and preserved ticks? Why are existing mixed-offset rows not rewritten?
- Berke: Why check expected prior state and supported technician IDs atomically? Why distinguish demo roles from authentication? Which records survived recovery and which did not? Why retain a previous image and separate restore volume?

Do not claim full SRS approval, completed usability timing, production authentication, final integration or final release until the corresponding evidence is actually available.
