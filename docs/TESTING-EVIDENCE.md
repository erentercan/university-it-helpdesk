# Test evidence audit — issue #12

Date: 2027-01-01. Baseline: [b10724a](https://github.com/erentercan/university-it-helpdesk/commit/b10724ab6c4b65e41cb8e3628e03d88f322dee9b). Application code is unchanged from b338870; Docker and documentation were subsequently integrated. This is a retrospective evidence index, not a reconstructed test run. Prepared with ChatGPT assistance under Eren's direction.

## 1. Red–Green–Refactor history

Read original logs in [evidence/TDD](../evidence/TDD/) and compare the linked source/test commits. Counts below are the recorded counts of each run, not the number of separate cycles. A commit labelled Red or Green alone does not establish an executed stage. A Red failure before implementing a planned requirement is expected TDD, not a regression in a released product.

| Candidate | Contributor / scope | Red: test commit, observed result | Green: implementation, observed result | Refactor evidence / assessment |
| --- | --- | --- | --- | --- |
| TDD-01 | Eren / REQ-01, valid creation | [8364d9b](https://github.com/erentercan/university-it-helpdesk/commit/8364d9b), [log](../evidence/TDD/REQ-01-red.txt): expected 201, got 404; 1 failed, 1 passed | [1d47d51](https://github.com/erentercan/university-it-helpdesk/commit/1d47d51), [log](../evidence/TDD/REQ-01-green.txt): 2 passed | Separate contemporaneous refactor not identified. Later shared test-isolation refactor below. Red–Green established. |
| TDD-02 | Eren / REQ-01, reject blank title | [d2f8fae](https://github.com/erentercan/university-it-helpdesk/commit/d2f8fae), [log](../evidence/TDD/REQ-01-empty-title-red.txt): expected 400, got 201; 1 failed, 2 passed | [5dbce26](https://github.com/erentercan/university-it-helpdesk/commit/5dbce26), [log](../evidence/TDD/REQ-01-empty-title-green.txt): 3 passed | Distinct refactor not identified. Red–Green established. |
| TDD-03 | Eren / REQ-01, cross-instance persistence | [59e0f74](https://github.com/erentercan/university-it-helpdesk/commit/59e0f74), [log](../evidence/TDD/REQ-01-sqlite-red.txt): expected 200, got 404; 1 failed, 3 passed | [3dbfd3c](https://github.com/erentercan/university-it-helpdesk/commit/3dbfd3c), [log](../evidence/TDD/REQ-01-sqlite-green.txt): 4 passed | Shared isolation refactor later covers persistence tests; no separate contemporaneous refactor. |
| TDD-04 | Eren / REQ-01, description/category validation | [0805748](https://github.com/erentercan/university-it-helpdesk/commit/0805748), [log](../evidence/TDD/REQ-01-validation-red.txt): 3 invalid input cases failed, expected 400 got 201 | [89301da](https://github.com/erentercan/university-it-helpdesk/commit/89301da), [log](../evidence/TDD/REQ-01-validation-green.txt): 7 passed | Distinct refactor not identified. Red–Green established. |
| TDD-05 | Hasan / #3, list/filter/dashboard | [88a74db](https://github.com/erentercan/university-it-helpdesk/commit/88a74db), [log](../evidence/TDD/ticket-list-dashboard-red.txt): 9 new cases failed | [7baf0ad](https://github.com/erentercan/university-it-helpdesk/commit/7baf0ad), [log](../evidence/TDD/ticket-list-dashboard-green.txt): 18 passed | [65d2fbb](https://github.com/erentercan/university-it-helpdesk/commit/65d2fbb), shared mapping, [log](../evidence/TDD/ticket-list-dashboard-refactor.txt): 18 passed. Complete grouped cycle; [local-to-published map](../evidence/TDD/ticket-list-dashboard-commit-map.md). |
| TDD-06 | Berke / #4, assignment and state rules | [20e5260](https://github.com/erentercan/university-it-helpdesk/commit/20e5260), [log](../evidence/TDD/REQ-02-03-red.txt): 3 failed, 10 passed | [3d2dee7](https://github.com/erentercan/university-it-helpdesk/commit/3d2dee7), [log](../evidence/TDD/REQ-02-03-green.txt): 13 passed | [b0caf90](https://github.com/erentercan/university-it-helpdesk/commit/b0caf90), centralized role checks, storage result separation and concurrency/migration test; [log](../evidence/TDD/REQ-02-03-refactor.txt): 14 passed. Complete grouped cycle, refactor also adds a test. |
| TDD-07 | Eren (AI-assisted) / CR-03 priority rule, #9 / PR #16 | [0573f34](https://github.com/erentercan/university-it-helpdesk/commit/0573f34), [Red CI](https://github.com/erentercan/university-it-helpdesk/actions/runs/53142363120) at 6534514: 24 passed, 3 failed (urgent ordering, invalid value, missing default) | [5fe56da](https://github.com/erentercan/university-it-helpdesk/commit/5fe56da), [Green CI](https://github.com/erentercan/university-it-helpdesk/actions/runs/53143145954): 27 passed | [051321f](https://github.com/erentercan/university-it-helpdesk/commit/051321f), shared priority validation, [Refactor CI](https://github.com/erentercan/university-it-helpdesk/actions/runs/53143388419): 27 passed; Windows report 27 passed (HEAD absent in excerpt). Complete grouped cycle, merge/review pending. |

Eren's later shared refactor: [99aef4c](https://github.com/erentercan/university-it-helpdesk/commit/99aef4c) introduced temporary database lifecycle; [15545fc](https://github.com/erentercan/university-it-helpdesk/commit/15545fc), [ce5b04f](https://github.com/erentercan/university-it-helpdesk/commit/ce5b04f), [4565f00](https://github.com/erentercan/university-it-helpdesk/commit/4565f00), [c7d5f40](https://github.com/erentercan/university-it-helpdesk/commit/c7d5f40), [62048b7](https://github.com/erentercan/university-it-helpdesk/commit/62048b7) migrated test hosts; [401c74d](https://github.com/erentercan/university-it-helpdesk/commit/401c74d) added isolation regression. [CI 52535137988](https://github.com/erentercan/university-it-helpdesk/actions/runs/52535137988) is the recorded 10/10 passing evidence. This later refactor supports the creation/persistence test suite as a whole, not four independent Refactor stages. The form integration tests at 872e7c5 were added after the form implementation and are not counted as test-first.

**Conservative audit:** three complete contemporaneous grouped cycles (Hasan, Berke, Eren's CR-03 candidate), four genuine Red–Green pairs (Eren), and one later shared test-suite refactor (Eren). The course target of five independently evidenced complete representative cycles, at least one per member, is not yet certified. Complete two additional real cycles. CR-03 candidate now has one full verified cycle; final review/merge and manual acceptance are pending. If the instructor accepts delayed shared refactoring, present its exact chronology, not an invented historical stage. Do not multiply a parameterized test into separate TDD cycles.

## 2. Existing executable test inventory

[Main CI 53013413010](https://github.com/erentercan/university-it-helpdesk/actions/runs/53013413010), job 164148574198, passed **24 / 24**, zero failed or skipped. [TRX artifact](https://github.com/erentercan/university-it-helpdesk/actions/runs/53013413010/artifacts/18350201776). This is pass count, not line or branch coverage.

| Test class | Executed cases (facts/theory data) | Scope | Trace |
| --- | ---: | --- | --- |
| HealthEndpointTests | 1 | HTTP smoke | GET /health |
| TicketCreationTests | 2 | HTTP creation and missing title | SR-01–03 |
| TicketValidationTests | 3 | HTTP blank description and invalid category | SR-02 |
| TicketPersistenceTests | 1 | HTTP and SQLite cross-host retrieval | SR-03–04 |
| TicketFormTests | 2 | Razor form and antiforgery submission | SR-01–03 |
| TicketDatabaseIsolationTests | 1 | Separate databases and cleanup | Test infrastructure |
| TicketListDashboardTests | 9 | Razor/SQLite list, filters, empty state, grouped counts | SR-05–07 |
| TicketWorkflowTests | 3 | HTTP role/lifecycle rejection and persistence | SR-08–12 |
| AssignmentStorageTests | 2 | Repository and workflow integration; migration, concurrency, shared reads | SR-07, SR-09–12 |
| Total | 24 | Predominantly integration tests; not 24 isolated unit tests | |

At least three distinct integration scenarios exist (creation/persistence, list/dashboard, role-controlled workflow). Manual acceptance scenarios AT-01–04 are documented in [integration verification](INTEGRATION-VERIFICATION.md) and [observations](../evidence/tests/manual-acceptance-2026-12-31.md). Independent Docker smoke and persistence were performed by Eren, with [initial setup](https://github.com/erentercan/university-it-helpdesk/pull/14#issuecomment-8281098226) and [supplemental evidence](https://github.com/erentercan/university-it-helpdesk/pull/14#issuecomment-8281124203). Client acceptance remains separate.

Coverage gaps to investigate: isolated business-rule unit tests without web host/SQLite, invalid input asserting no inserted row rather than only HTTP status, browser-side invalid submission, deterministic tie-break and UI status filter beyond manually observed cases, exact NFR matrices, real read authorization and unapproved operational rules. These are audit observations, not fabricated failures.

## 3. Measured code coverage

Target: at least 80% **line coverage of the core business source**, a proposed metric interpretation for the course target. Report branch coverage separately where the collector supplies it; do not claim an unmeasured percentage. Scope declared before execution: Program.cs (minimal API validation/role resolution), Data/TicketWorkflow.cs, Data/TicketRepository.cs, Data/TicketRepository.Workflow.cs, Pages/CreateTicket.cshtml.cs, Pages/Tickets.cshtml.cs and Pages/Dashboard.cshtml.cs. Exclude generated Razor, test assemblies, external packages and DTO-only models. Use unique executable source lines per file; combine hits across classes sharing a file, not average percentages across unequal files. Report file-level lines covered/total, aggregate ratio and collector limitations; do not silently omit a missing core file. The project uses VSTest with Microsoft.NET.Test.Sdk 17.14.1. Microsoft documents Cobertura collection via `--collect "Code Coverage;Format=Cobertura"` ([source](https://learn.microsoft.com/en-us/visualstudio/test/customizing-code-coverage-analysis?view=visualstudio)). No package or runtime change required for the initial attempt.

PowerShell (from clean baseline; results go to a unique temporary folder):
```powershell
git rev-parse HEAD
$results = Join-Path $env:TEMP ("helpdesk-coverage-" + [guid]::NewGuid())
dotnet test tests/HelpDesk.Tests/HelpDesk.Tests.csproj --configuration Release --collect "Code Coverage;Format=Cobertura" --results-directory "$results" --logger "trx;LogFileName=coverage-tests.trx"
Get-ChildItem $results -Recurse -Filter *.xml | Select-Object FullName
```

**Actual result (2027-01-01): PASS.** Eren ran the Release suite with Cobertura collection: 24 passed, 0 failed/skipped; 3.1 s test duration, 7.4 s overall. All seven predeclared core files present. Unique executable source lines: **251/257 = 97.67%** (target 80% met). Branches: **81/86 = 94.19%**. Raw HelpDesk.Web package: 92.93% lines, 94.79% branches. [Detailed measured evidence, per-file counts, original XML hash and gaps](../evidence/tests/coverage-windows-2027-01-01.md). Original raw XML retained locally because it contains workstation paths; public evidence is a derived summary. The immediately following local Git status/HEAD output confirmed a clean checkout at b10724a. Form invalid-input paths and default-path fallback are uncovered. Coverage is not proof of correctness.

## 4. Isolated controlled fault exercise

**Executed on 2027-01-01:** [Windows fault and restoration evidence](../evidence/tests/fault-injection-windows-2027-01-01.md). Original targeted test passed (403, exit 0); deliberately faulted build passed compilation but failed the test (expected Forbidden, actual NoContent, exit 1); restored full regression passed 24/24 (exit 0). Detached worktree based on b10724a, isolated synthetic data, no broken-source commit. Follow-up output confirms clean detached worktree at the exact baseline, successful removal without force, and clean original repository. This is a controlled detection exercise, not an extra TDD cycle or a production incident.

## 5. Defect and prevention analysis

Severity here is a proposed educational rating (High = integrity/loss risk, Medium = material functional or evidence gap, Low = limited presentation issue); not a claim of production incident.

| ID / type | Observed symptom / evidence | Root cause / impact | Correction / regression / prevention |
| --- | --- | --- | --- |
| DEF-01 / expected pre-implementation Red, Medium | TDD-02: blank title returned 201 rather than 400 | Initial creation endpoint lacked blank-title validation; unusable tickets possible | 5dbce26 added rejection; 3/3 Green log, current creation test. Keep boundary tests and explicitly verify no row on invalid input. |
| DEF-02 / expected pre-implementation Red, High | TDD-03: second app instance could not retrieve created ticket, expected 200 got 404 | No durable repository/detail retrieval in initial implementation; data unavailable across hosts | 3dbfd3c SQLite persistence and GET; 4/4 Green log, current persistence test plus independent Docker recreation. Maintain isolated temp DB and persisted-field comparisons. |
| DEF-03 / actual review finding, High (test-data risk) | [PR #5 review](https://github.com/erentercan/university-it-helpdesk/pull/5#pullrequestreview-6543347646) flagged shared default database used by integration tests | Missing per-test path override/cleanup risked data contamination and nondeterministic tests; no actual personal data loss claimed | 99aef4c through 401c74d, separate temporary database lifecycle, cleanup and isolation regression, [10/10 CI](https://github.com/erentercan/university-it-helpdesk/actions/runs/52535137988). Require test host path isolation in review. |
| DEF-04 / actual documentation defect, Medium | [PR #8 review](https://github.com/erentercan/university-it-helpdesk/pull/8) reported PlantUML class syntax error | Sequence-style database declaration in class model prevented rendering | f85f20d class stereotype, corrected GET/PUT lifelines; [PR #13](https://github.com/erentercan/university-it-helpdesk/pull/13) supplies rendered SVGs and reported local rendering. Verify generated diagrams before final export. |
| DEF-05 / process nonconformance, Medium | PR #7 merged before recorded peer review | Review gate not enforced before merge, risking missed defects | Retrospective human review with assistance recorded; later PR #13 and #14 reviewed/approved before merge. Confirm actual CI and reviewer before future merges; do not backdate. |

The first two rows are development-stage missing behavior exposed by genuine TDD, not claims of shipped defects. The [fault exercise](../evidence/tests/fault-injection-windows-2027-01-01.md) supplies a distinct observed detection/restoration record. See [Kanban flow](KANBAN-FLOW.md) for process changes.

## 6. Change and contribution gate

The priority design from #9 was liked by the external simulated stakeholder according to Eren; [draft PR #16](https://github.com/erentercan/university-it-helpdesk/pull/16) contains a verified Red–Green–Refactor cycle (24 pass/3 fail → 27 pass → 27 pass). Record the actual stakeholder request, old/new rule and source, revise tests first, implement, refactor and rerun; update SRS, decision table, UML and links. No arbitrary new policy is introduced by this audit. PR #5 review was delegated with disclosed AI assistance; #7 review was retrospective; #13 and #14 have actual Eren review comments and approval records, with technical assistance. Final individual contribution claims must retain author/tester/reviewer and limitations; evidence paths alone do not establish unaided work.

Issue #12 stays open pending additional full TDD evidence, rule-change regression and review. Coverage target met; fault detection and restoration regression demonstrated.
