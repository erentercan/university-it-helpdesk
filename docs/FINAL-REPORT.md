# Final delivery report — University IT Help Desk System

**Course:** Software Engineering Semester Project — Process Management, Requirements Engineering and DevOps  
**Team:** Eren Tercan · Hasan Hüseyin Demir · Berke Ozan  
**Method:** Kanban | **Date:** 1 January 2027

This is a delivery report draft based on the verified repository evidence available at preparation. Main includes PRs #15, #17 and #19; PR #16 is a separately tested integration candidate. The final release tag, revision, integrated test count and measurement results must be confirmed from the final CI run before submission. The report deliberately distinguishes delivery evidence from outstanding acceptance.

## 1. Problem, client and bounded product

The simulated University IT Department needs a simple record of technical support requests and a traceable path from submission to resolution. Students/staff submit problems, technicians operate the workflow, the IT manager monitors workload, and university administration benefits from reliable support without necessarily using the system. Tarık Bozğan participated as an external simulated stakeholder on 1 January; the session is reported by Eren, not an interview with a real IT employee. The system uses synthetic records only.

The five core capabilities in the proposal are ticket creation with category, list/filter/detail, assignment, controlled status changes, and a dashboard. The priority change adds Normal/Urgent within this scope. Email, live chat, automated diagnosis and external university integrations are excluded. The browser supports submission, lists and dashboard; assignment/status operations are API-only. The development-only demo role is process-wide, not authentication. Read access is unrestricted in the local prototype, so a public deployment or real student data is not appropriate.

## 2. Feasibility and technical decisions

C#/.NET 10, ASP.NET Core Razor Pages/minimal APIs, SQLite, xUnit, GitHub Actions, GitHub Projects and Docker support a small three-person local delivery without cloud or institutional data. Razor Pages and APIs share one repository, avoiding competing stores; SQLite keeps deployment simple but is not a distributed database. Parameterized SQL updates include the expected prior state and valid assignee, protecting workflow consistency under concurrent attempts. Server configuration rather than client JSON determines demo staff permissions. The production configuration denies staff writes. See [SRS](SRS.md), [models](UML-MODELS.md) and [deployment](DEPLOYMENT.md).

Toolchain: issue and board → short branch → tests and implementation → review/CI → merge → versioned image and private Compose deployment → health, recovery and evidence. Git history and linked reports preserve attribution.

## 3. Requirements and evolution

Document analysis of the proposal and issues was supplemented by reported direct prototype feedback and structured choice questions. The SRS contains six user requirements, twelve functional system requirements, four measurable NFR proposals, two form specifications, a workflow decision table and three detailed scenarios. The use-case, class, creation/denied-close sequence and lifecycle diagrams were rendered and technically checked.

Important ambiguity: the proposal mentions an authorized technician, while the integrated prototype permits Technician or Manager for staff operations. That is an explicit prototype assumption; real closing authority and ownership remain unresolved. Broad read visibility conflicts with requester privacy.

| Change | Origin and old rule | Revised request and status |
| --- | --- | --- |
| CR-01 | Reported stakeholder feedback; shared reads | Requester sees own tickets only. Requested; identity, staff/dashboard visibility and exact policy need agreement. Not implemented. |
| CR-02 | Reported feedback; forward-only lifecycle | Reopen unresolved problems, students and staff, unlimited. Requested; state/ownership/assignment details need agreement. Not implemented. |
| CR-03 | Reported priority feedback; newest-first list | Choose Normal/Urgent, show urgent first with text and color, retain original order within priority. Candidate PR #16 verified: default Normal, reject invalid priority, persist it, preserve filters. Reported design approval is not whole-SRS approval. |

CR-03 trace: stakeholder choice [#9](https://github.com/erentercan/university-it-helpdesk/issues/9) → UR-01/SR-01–05/FS-01/SC-02 → TicketPriorityTests and code [#16](https://github.com/erentercan/university-it-helpdesk/pull/16) → revised UML [#18](https://github.com/erentercan/university-it-helpdesk/pull/18) → combined CI [53158306401](https://github.com/erentercan/university-it-helpdesk/actions/runs/53158306401). CR-01/02 are genuine requests but not delivered changes. Full independent human requirements inspection and regular client follow-up remain incomplete.

## 4. Kanban and collaboration

The proposal sets Backlog → Ready → In Progress → Review → Done, WIP 2 and 1 for development and review. The dated [flow report](KANBAN-FLOW.md) preserves actual observations: 31 December and 1 January board counts Backlog 0, Ready 4, In Progress 1, Review 0, Done 2. Throughput 2 closed issues; mean commit-to-issue-close proxy 56.93 h (n=2). The 1 January observation reported issue #4 age 117.87 h from creation and 49.17 h from first attributable commit. The board is stale against repository activity, so displayed WIP is not a guarantee of actual WIP; exact historical state transitions are unavailable.

Bottleneck: assignment/status code is integrated but stakeholder policy and acceptance keep #4 open. Concrete improvements include (1) review before merge on #17 after retrospective review exposed #7's missing pre-merge gate; (2) correction of UML syntax and rendering, then coordinated CR-03 model/source updates #18; (3) per-test database isolation following the PR #5 review and the corrected evidence scope after #15 review. These are actual linked improvements, not invented retrospectives. Team policy agreement, board reconciliation and recurring improvement discussions remain limitations.

Definition of Done for remaining work: accepted criteria, passing relevant tests, peer review, successful CI, updated trace links, and no unresolved critical defect for intended use. Do not claim this policy was fully agreed before the first increment. #7 was merged before recorded review and was retrospectively reviewed; later PRs demonstrate a better gate. Review/approval assistance is recorded in the actual history.

## 5. Testing and defect learning

[Testing evidence](TESTING-EVIDENCE.md) distinguishes complete representative cycles from partial historical pairs. Five complete grouped cycles have evidence at this snapshot: Hasan's list/dashboard, Berke's initial workflow, Eren's CR-03 candidate, Berke's invalid-stored-assignee fix and Hasan's UTC timestamp normalization candidate. Eren also has four genuine Red–Green pairs with later shared test refactoring; they are not inflated into independent complete cycles. The fifth cycle (#21) has committed local Red/Green/Refactor outputs (27 pass/3 fail → 30/30 → 30/30) and an approved technical review. It canonicalizes new writes only; preexisting mixed-offset rows are not migrated. Final combined CI and merge remain pending.

| Evidence | Observed result |
| --- | --- |
| Baseline b10724a, Windows Release | 24/24; core executable line coverage 251/257 (97.67%), branch coverage 81/86 (94.19%); seven-file predeclared scope only |
| CR-03 #16 | Red 24 pass/3 fail → Green 27/27 → Refactor 27/27; local Windows 27/27; browser urgent label/order observed |
| Invalid-assignee #17 | Red 24 pass/3 fail → Green 27/27 → Refactor 27/27; main post-merge CI successful |
| Combined #16 + #17 candidate | 30/30 on merge 95c207b, recovery/package succeeded; Hasan also reported independent local 30/30 and isolated HTTP checks |
| UTC normalization #21 | Local Red 27 pass/3 fail → Green 30/30 → Refactor 30/30; review approved, combined main integration pending |
| Fault injection | Original 403 test passed; temporarily removed guard, expected 403 got 204, test failed; restored full 24/24 and clean worktree removed |

Representative defect lessons: missing validation returned 201 for blank title during Red; missing durable retrieval returned 404 during Red; shared default test database threatened isolation and was corrected; malformed PlantUML class syntax was corrected and diagrams rendered; invalid stored assignee previously allowed advancement and #17 corrected the atomic SQL guard. The authorization fault was deliberately injected in a detached temporary worktree, not a production incident.

Integration tests cover real SQLite, web endpoints/pages and concurrent start; guided manual acceptance demonstrates creation/restart, filtering/dashboard, staff transitions and denied requester closure. Developer acceptance evidence is not independent client acceptance. See [integration verification](INTEGRATION-VERIFICATION.md) and [fault evidence](../evidence/tests/fault-injection-windows-2027-01-01.md).

## 6. NFR checks and operational delivery

The four measurable thresholds are specified in the SRS. The new reproducible [measurement script](../ops/measure_nfr.py) exercises 1,000 synthetic tickets, ten warmups and 100 sequential GETs per route, 20 complete records across a clean process restart, and 12 forbidden writes with unchanged records. It uses a real local Release host on the CI runner; runner latency is not certification of student-PC performance. Actual [NFR run 53161464139](https://github.com/erentercan/university-it-helpdesk/actions/runs/53161464139), job 164622757631, checked out merge bb6e7459165ad7ea500ad937d484c84cefcbb19e. Linux Azure runner, four logical CPUs, SDK 11.0.101 compiling the net10.0 application. NFR-01: /Tickets p95 9.481 ms, /Dashboard p95 0.764 ms, 100/100 within 500 ms for each; hosted-runner observation only. NFR-02: 20/20 complete records equal after restart. NFR-03: 12/12 commands returned 403 and unchanged records. [Raw measurement artifact](https://github.com/erentercan/university-it-helpdesk/actions/runs/53161464139/artifacts/18410930524). This run predates CR-03 integration; repeat on final source. NFR-04 requires three first-time human participants, so the one reported stakeholder session without task times is insufficient. Thresholds are proposed rather than formally stakeholder-approved.

CI builds and tests, packages a versioned image, publishes TRX/recovery logs, deploys privately, tests an intentionally damaged backup checksum and restores the intact snapshot into a fresh volume. Eren independently built/recreated the Docker environment from an updated Windows checkout at b10724a, retrieved a preserved synthetic ticket and verified list/dashboard/health. This is not a fresh-clone setup, real outage or arbitrary schema rollback guarantee. See [PR #14](https://github.com/erentercan/university-it-helpdesk/pull/14) and [main CI](https://github.com/erentercan/university-it-helpdesk/actions/runs/53013413010).

## 7. Risks and deviations

The proposal listed limited time, TDD difficulty, integration conflicts and unclear requirements. Current risk assessment is a retrospective planning record, not a backdated weekly review.

| Risk | Owner | Likelihood / impact | Mitigation / remaining exposure |
| --- | --- | --- | --- |
| Incomplete client decisions and privacy | Eren | High / high | Local synthetic prototype, explicit CR-01/02 and pending closure/deadline decisions; no production exposure |
| Insufficient TDD or review evidence | All | Medium / high | Genuine linked Red/Green/Refactor, peer review gates, fifth cycle evidenced, integration outstanding |
| Board drift and limited time | Hasan | High / medium | Dated flow snapshots, coordinate open issues and document missing transitions |
| Migration or rollback data loss | Berke | Medium / high | Isolated volume, backup/checksum/recovery rehearsal; no guarantee beyond tested versions |
| Final artifact scope mismatch | Eren | Medium / high | Pin reviewed source revision, verify latest CI and coverage scope; do not label candidate as released |
| Unmeasured usability | All | High / medium | Record actual first-time tasks/time when available; explicitly report missing measurement |

Main deviations: workflow is API-only, real identity/privacy and reopen/deadline policies not delivered, feedback cadence and independent requirements review not established, one historical pre-merge review missed. Checkpoints cannot be reconstructed as continuous six-week evidence solely from late repository activity.

## 8. Contributions and learning

- **Eren Tercan:** creation, validation and SQLite persistence (#5), form testing and test isolation, integrated evidence/SRS (#8), stakeholder feedback and priority change (#16), coverage/fault execution, independent Docker setup and review of #13/#14/#17/#18/#19.
- **Hasan Hüseyin Demir:** list/filter/dashboard implementation and tests (#6), UML correction and Kanban measurements (#13), CR-03 diagrams (#18), integrated priority review and dated Kanban update (#19). UTC normalization test-first fix (#21), with captured local runs and approved review.
- **Berke Ozan:** assignment/state rules and storage tests (#7), private Docker/CI recovery (#14), invalid-assignee TDD (#17), testing-evidence review (#15).

The work used AI assistance for code, tests, documentation, diagnosis and technical review under team members' direction; specific delegated reviews are disclosed in their records. No assistance-generated statement is treated as independent stakeholder testimony or an unaided human review. Each student must personally explain and defend their contribution.

## 9. User quick start and demonstration

Use the reviewed revision and its successful CI artifact. For local development: `dotnet run --project src/HelpDesk.Web` with a disposable configured SQLite path. Visit /CreateTicket, submit synthetic title/description/category (priority in CR-03), inspect /Tickets and /Dashboard. Staff operations require Development and server-set HelpDesk:DemoRole; PUT /tickets/{id}/assignment with {"value":"tech-01"}, then PUT /tickets/{id}/status with In Progress, Resolved, Closed. Restart as Requester and demonstrate 403 on closure of a separate assigned Resolved ticket; do not change real data. For private Docker setup, see [DEPLOYMENT.md](DEPLOYMENT.md). Production refuses simulated staff writes.

## 10. Delivery verdict and evidence

The tested local MVP is coherent; release readiness is conditional on final peer review and integrated CI. Outstanding course evidence is not hidden: final integration of fifth cycle, independently reviewed requirements, exact policy decisions, recurring feedback/discussions, full NFR validation/usability and final client acceptance. Use the [single evidence index](EVIDENCE-INDEX.md) and [repository](https://github.com/erentercan/university-it-helpdesk), [board](https://github.com/users/erentercan/projects/1/views/1), [Actions](https://github.com/erentercan/university-it-helpdesk/actions). Confirm instructor access and update final revision/tag from actual successful run before submission.
