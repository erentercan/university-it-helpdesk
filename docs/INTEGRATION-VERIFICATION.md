# Integrated MVP verification

## Verified baseline — 2026-12-31

- Main commit: [b338870](https://github.com/erentercan/university-it-helpdesk/commit/b3388700004fe30b7b3187bf1d74682716d66ab0)
- Pull requests #5, #6 and #7 are merged.
- [Post-merge CI run 52972800242](https://github.com/erentercan/university-it-helpdesk/actions/runs/52972800242), job 164012628682: checkout, restore, Release build, test and report upload succeeded.
- The actual Actions job log reports: `Passed! - Failed: 0, Passed: 24, Skipped: 0, Total: 24`.
- [Published TRX artifact](https://github.com/erentercan/university-it-helpdesk/actions/runs/52972800242/artifacts/18332968391).
- These are existing CI results, inspected for this document; no new local execution or manual acceptance is claimed.

## Feature-to-evidence mapping

| Requirement / issue | Implementation | Existing automated evidence |
| --- | --- | --- |
| REQ-01 / #2 | CreateTicket page, POST /tickets, GET /tickets/{id}, TicketRepository | TicketCreationTests, TicketValidationTests, TicketPersistenceTests, TicketFormTests, TicketDatabaseIsolationTests |
| #3 | Tickets page, category/status filters, Dashboard page, shared repository | List/filter/dashboard HTTP and SQLite integration tests, PR #6 evidence |
| REQ-02 and REQ-03 / #4 | TicketWorkflow, assignment/status PUT endpoints, guarded SQLite updates | TicketWorkflowTests, AssignmentStorageTests, PR #7 evidence |

The total test count is not a code-coverage measurement or proof that all acceptance requirements are satisfied.

## Manual acceptance run sheet (not yet executed against this baseline)

Use a disposable SQLite database, synthetic data, and a private local server. See [DEVELOPMENT.md](DEVELOPMENT.md) and [REQ-02-03.md](REQ-02-03.md).

| ID | Scenario | Expected result | Actual result |
| --- | --- | --- | --- |
| AT-01 | Open /CreateTicket, enter valid synthetic data, submit; restart and retrieve ticket | Confirmation with generated ID, Open status, persistent data | Pending |
| AT-02 | Create tickets in two categories, filter /Tickets and inspect /Dashboard | Exact matches and matching counts, including zero | Pending |
| AT-03 | Assign an Open ticket as simulated staff, advance to In Progress, Resolved and Closed | Assignment and each state persist; dashboard/list reflect each step | Pending |
| AT-04 | Restart with Requester demo role, attempt a staff-only write; retrieve ticket | 403, original status/assignment unchanged | Pending |

For each scenario record date, tester, commit, exact input, actual output, pass/fail and a screenshot or log. Do not count this run sheet as completed evidence.

## Review and limitations

PR #7 merged without a recorded GitHub peer review. A technical post-merge check is recorded on #7; the independent student review remains outstanding and must not be backdated. Issue #4 is open. PR #5's approval was delegated under Hasan's direction; independent human review evidence remains to be confirmed.

The application is a synthetic-data prototype. Assignment/status operations are API-only and enabled for a configured development-process demo role, not authenticated per-user access. Read authorization, closing/reassignment/ownership decisions, production identity, Docker delivery/recovery and measurable NFR verification remain outstanding or unvalidated.

Prepared with ChatGPT assistance under Eren's direction, using source inspection and existing GitHub Actions evidence.
