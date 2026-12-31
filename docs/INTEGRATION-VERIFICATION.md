# Integrated MVP verification

## Verified baseline — 2026-12-31

- Main commit: [b338870](https://github.com/erentercan/university-it-helpdesk/commit/b3388700004fe30b7b3187bf1d74682716d66ab0)
- Pull requests #5, #6 and #7 are merged.
- [Post-merge CI run 52972800242](https://github.com/erentercan/university-it-helpdesk/actions/runs/52972800242), job 164012628682: checkout, restore, Release build, test and report upload succeeded.
- The actual Actions job log reports: `Passed! - Failed: 0, Passed: 24, Skipped: 0, Total: 24`.
- [Published TRX artifact](https://github.com/erentercan/university-it-helpdesk/actions/runs/52972800242/artifacts/18332968391).
- These are existing CI results, inspected for this document.
- Eren separately ran the full suite on Windows after pulling main at `b338870`: **24 passed, 0 failed, 0 skipped**. See [sanitized local test output](../evidence/tests/main-windows-2026-12-31.md). Guided manual acceptance was also performed on the same baseline; results below.

## Feature-to-evidence mapping

| Requirement / issue | Implementation | Existing automated evidence |
| --- | --- | --- |
| REQ-01 / #2 | CreateTicket page, POST /tickets, GET /tickets/{id}, TicketRepository | TicketCreationTests, TicketValidationTests, TicketPersistenceTests, TicketFormTests, TicketDatabaseIsolationTests |
| #3 | Tickets page, category/status filters, Dashboard page, shared repository | List/filter/dashboard HTTP and SQLite integration tests, PR #6 evidence |
| REQ-02 and REQ-03 / #4 | TicketWorkflow, assignment/status PUT endpoints, guarded SQLite updates | TicketWorkflowTests, AssignmentStorageTests, PR #7 evidence |

The total test count is not a code-coverage measurement or proof that all acceptance requirements are satisfied.

## Manual acceptance results — 2026-12-31

Eren ran the scenarios on a private local server with synthetic records and a disposable SQLite database. See [actual acceptance evidence](../evidence/tests/manual-acceptance-2026-12-31.md), [DEVELOPMENT.md](DEVELOPMENT.md) and [REQ-02-03.md](REQ-02-03.md).

| ID | Scenario | Expected result | Actual result |
| --- | --- | --- | --- |
| AT-01 | Open /CreateTicket, enter valid synthetic data, submit; restart and retrieve ticket | Confirmation with generated ID, Open status, persistent data | PASS — confirmation and retrieval after restart |
| AT-02 | Create tickets in two categories, filter /Tickets and inspect /Dashboard | Exact matches and matching counts, including zero | PASS — two records, Network filter and correct initial counts |
| AT-03 | Assign an Open ticket as simulated staff, advance to In Progress, Resolved and Closed | Assignment and each state persist; dashboard/list reflect each step | PASS for API workflow and dashboard; manual status-filtered list at each step not inspected |
| AT-04 | Restart with Requester demo role, attempt a staff-only write; retrieve ticket | 403, original status/assignment unchanged | PASS — HTTP 403, state Resolved and assignee unchanged |

Results are transcribed from the tester's real terminal output and screenshots. The manual status-filtered list check at each transition is not claimed; separate automated tests cover list/dashboard consistency. No independent stakeholder acceptance is claimed.

## Review and limitations

PR #7 merged without a recorded GitHub peer review. A technical post-merge check is recorded on #7. Eren subsequently inspected three workflow-related files with technical assistance, verified the CI summary and submitted a retrospective review comment on 2026-12-31 at 13:47 UTC. This does not satisfy the original pre-merge review gate and must not be backdated. Issue #4 is open. PR #5's approval was delegated under Hasan's direction; independent human review evidence remains to be confirmed.

The application is a synthetic-data prototype. Assignment/status operations are API-only and enabled for a configured development-process demo role, not authenticated per-user access. Read authorization, closing/reassignment/ownership decisions, production identity, Docker delivery/recovery and measurable NFR verification remain outstanding or unvalidated.

Prepared with ChatGPT assistance under Eren's direction, using source inspection and existing GitHub Actions evidence.
