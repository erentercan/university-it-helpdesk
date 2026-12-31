# Manual acceptance evidence — 2026-12-31

Tester: Eren Tercan. Tested baseline: main `b338870`, previously pulled and tested on Windows. Private local ASP.NET Core development server at 127.0.0.1:5072; disposable SQLite database; synthetic records only. Evidence below is transcribed from the tester's supplied PowerShell output and browser screenshots. The original desktop screenshots are not included in the public repository.

## AT-01 — Create and persist a support ticket

Input: title `Wi-Fi Connection Problem`, description `Unable to connect to the university Wi-Fi network in the computer lab.`, category `Network`.

Observed browser confirmation: "Ticket created successfully.", ticket ID `c670670f-6474-42ce-aafc-03f52f9e6980`, title as entered and status Open. The record was subsequently retrieved after restarting the application with the same database and changing the demo role to Requester. The returned title, description, category, ID and assignee matched; status was Resolved after the intervening valid workflow operations.

Result: PASS (creation and persistence).

## AT-02 — List, category filter and dashboard

A second synthetic ticket, Printer Problem (Hardware), was created with ID `bcba1c36-8b4a-424e-8b39-caef2e30d31c`. Its confirmation displayed status Open.

Observed /Tickets: 2 matching tickets, Printer Problem first and Wi-Fi Connection Problem second; categories Hardware and Network, both Open. With category Network and All statuses selected, only Wi-Fi Connection Problem was shown (1 matching ticket). Initial /Dashboard displayed Open 2, In Progress 0, Resolved 0, Closed 0.

Result: PASS for the manual list, category filter and initial dashboard checks.

## AT-03 — Assign and advance a ticket

Using the configured Technician demo role, the tester sent PUT requests to the Wi-Fi ticket's /assignment endpoint with `{"value":"tech-01"}` and /status endpoint with `{"value":"In Progress"}`, then `{"value":"Resolved"}`. A GET confirmed each state and assignee tech-01. After AT-04's denied operation, the technician demo server was restarted and the tester sent `{"value":"Closed"}`.

Observed dashboard counts:

| Step | Open | In Progress | Resolved | Closed |
| --- | ---: | ---: | ---: | ---: |
| Initial | 2 | 0 | 0 | 0 |
| In Progress | 1 | 1 | 0 | 0 |
| Resolved | 1 | 0 | 1 | 0 |
| Closed | 1 | 0 | 0 | 1 |

Final tester-supplied PowerShell output excerpt:

```text
id           : c670670f-6474-42ce-aafc-03f52f9e6980
title        : Wi-Fi Connection Problem
description  : Unable to connect to the university Wi-Fi network in the computer lab.
category     : Network
status       : Closed
createdAtUtc : 2026-12-31T13:52:20.4936001+00:00
requesterId  :
assigneeId   : tech-01
```

Result: PASS for the API workflow, persisted record and dashboard counts. The status-filtered list at each workflow step was not manually inspected; automated coverage exists in AssignmentStorageTests and TicketListDashboardTests. A final manual closed-list check remains optional supplemental evidence.

## AT-04 — Reject unauthorized closing

While the Wi-Fi ticket was Resolved, the tester stopped and restarted the private development server with `HelpDesk__DemoRole=Requester` and retained the same database. The tester attempted PUT /tickets/{id}/status with `{"value":"Closed"}`. The client output was:

```text
HTTP Status: 403
```

The server log also recorded PUT /status returning 403 and the subsequent GET returning 200. The retrieved ticket remained Resolved, assignee tech-01, with the same ID and original data.

Result: PASS for the simulated unauthorized write and state preservation. This is not a test of production identity or user-specific read authorization.

## Scope and provenance

The acceptance session was performed by Eren with guided technical assistance. Observations are recorded from actual submitted screenshots and terminal output; unexecuted checks are not claimed. The separate Windows automated run and main CI each passed 24 tests. No independent stakeholder acceptance, code coverage, production authentication or deployment/recovery result is implied.
