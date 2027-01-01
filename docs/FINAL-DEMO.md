# Final demonstration — 15-minute runbook

Present in English. Use a private synthetic-data environment and a pinned verified revision. Verified integrated application revision [main fc6d992](https://github.com/erentercan/university-it-helpdesk/commit/fc6d9927a13e02c69b04d46a99b486f170b37729), [CI 53167484289](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484289) and [NFR 53167484326](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484326): 33/33, recovery and package succeeded; independent local ecaf4758 was the same full file tree. [Image artifact](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484289/artifacts/18413166127). [Actual candidate evidence](../evidence/tests/combined-delivery-verification-2027-01-01.md). Before presenting, verify final main/release exact SHA and matching CI/image, or label any unmerged candidate accurately. If presenter slots are reassigned, retain actual author/tester attributions; no one should claim another student's work as their own.

| Time | Presenter | Show |
| --- | --- | --- |
| 0:00–2:00 | Eren | Client problem, simulated stakeholder, five capabilities, bounded scope and CR-03 decision |
| 2:00–5:00 | Eren | Create two synthetic tickets; make the older one Urgent (CR-03 merged in main), show it first and highlighted; show category/status filters and dashboard |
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
$env:DOTNET_ENVIRONMENT = "Development"
$env:HelpDesk__DemoRole = "Technician"
$env:HelpDesk__DatabasePath = Join-Path $env:TEMP ("helpdesk-demo-" + [guid]::NewGuid() + ".db")
dotnet run --project src/HelpDesk.Web --no-launch-profile --urls "http://127.0.0.1:18081"
```

Keep that PowerShell session for controlled restarts; use a separate terminal for requests. Open http://127.0.0.1:18081/CreateTicket; create Urgent first and Normal second, then show the older Urgent above Normal on /Tickets, visible priority, filters and /Dashboard. Record a fresh synthetic GUID from a successful creation response. The offset-normalization edge in #21 is demonstrated by linked real integration tests and recorded Red/Green/Refactor; ordinary form/API creation already uses UTC, so do not stage a falsely broken browser demo. For workflow commands:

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

For NFRs, show the [actual candidate measurement](../evidence/tests/combined-delivery-verification-2027-01-01.md) and explain that both routes had 100/100 within 500ms (local p95 27.302/3.133ms, exact-main CI p95 10.715/1.041ms), restart 20/20 and denied unchanged 12/12; [main NFR evidence](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484326); [Reported NFR-04 observations](../evidence/tests/nfr-04-usability-2027-01-01.md): 3/3 first-time participants completed the task without help within 180 s (118, 140, 150 s; mean 136 s). This meets the reported timing/completion target; exact protocol setup and independent observation were not documented. Do not claim student-PC latency certification. Do not claim full SRS approval, independently verified usability protocol, production authentication or final release until the corresponding evidence is actually available.
