# Kanban flow and technical model audit — issue #10

Snapshot: 31 December 2026, 14:27 UTC (17:27 Türkiye), implementation baseline [b338870](https://github.com/erentercan/university-it-helpdesk/commit/b3388700004fe30b7b3187bf1d74682716d66ab0); reviewed documentation [PR #8](https://github.com/erentercan/university-it-helpdesk/pull/8), head 58f4014. AI-assisted work delegated by Hasan Hüseyin Demir. This is a dated observation, not a reconstructed or backdated board history.

## Live board observation

[University IT Help Desk — Kanban, View 1](https://github.com/users/erentercan/projects/1/views/1) was inspected read-only in the browser. No filter was applied. The actual column headings, counts, WIP indicators and cards were:

| Column | Actual count | Displayed limit | Issues at snapshot |
| --- | ---: | ---: | --- |
| Backlog | 0 | — | — |
| Ready | 4 | — | #9 Eren, #10 Hasan, #11 Berke, #12 Eren |
| In Progress | 1 | 2 | #4 Berke |
| Review | 0 | 1 | — |
| Done | 2 | — | #2 Eren, #3 Hasan |

Both displayed WIP limits are satisfied at this observation. #4 remains open despite PR #7 being merged: role-player decisions and read authorization are not resolved. The board has room for one additional active item; #10 was Ready when inspected. Avoid pulling every new task simultaneously. The board project description and README still show placeholder guidance, not a published policy. The board was not edited during this observation.

### Explicit workflow policy proposed for team review
- Backlog: capture new ideas with source/owner and no delivery commitment.
- Ready: acceptance criteria, owner, dependency readiness and a small feasible scope are stated. Pull work only if In Progress is below 2.
- In Progress: at most two items; use short feature/documentation branches; record current blockers (owner, dependency, time, next action). A blocked card remains counted in WIP, is not quietly treated as Done.
- Review: at most one item; actual PR links, evidence and acceptance checklist; obtain attributable peer review and passing relevant CI before merge. For unresolved stakeholder acceptance, record the limitation and keep the item open.
- Done: accepted scope, merged PR, successful CI/evidence, review record, linked issue closure and board update. Do not mark stakeholder decisions as done merely because code merged.

This is a proposed explicit policy consistent with the board's displayed limits and earlier issue instructions. Confirm it with teammates, then publish it in the board README. No team agreement is claimed.

## Actual flow metrics and source limitations

Use UTC and elapsed calendar hours, not working hours. PR opening-to-merge is a directly observable review/delivery interval. For cycle time use **first attributable test/code commit to issue closure** (proxy for beginning active work, explicitly not the exact In Progress transition). For unresolved work end at the snapshot and label it age. Issue creation-to-closure is lead time. Issue timeline API includes dated project-v2 status changes for #2, #3, #4 and #10, but does not expose old/new column names in those returned events; exact historical per-column durations and WIP cannot be established reliably from that output. Do not infer exact transition times from a final board snapshot. Commit times are Git metadata, not measured effort.

| Item | Issue created UTC | First attributable test commit (UTC) | Closed UTC | Lead time | Commit-to-close cycle proxy |
| --- | --- | --- | --- | ---: | ---: |
| [#2](https://github.com/erentercan/university-it-helpdesk/issues/2) | Dec 27 17:51:22 | [8364d9b](https://github.com/erentercan/university-it-helpdesk/commit/8364d9bd6a523983f4889f895a90e4d9ae1ad3d4), Dec 27 18:13:48 | Dec 30 22:25:14 | 76.56 h | 76.19 h |
| [#3](https://github.com/erentercan/university-it-helpdesk/issues/3) | Dec 27 17:51:30 | [88a74db](https://github.com/erentercan/university-it-helpdesk/commit/88a74db8d2840ad9ea53315a9884e8e67811ae47), Dec 29 10:09:36 | Dec 30 23:49:01 | 77.96 h | 37.66 h |
| [#4](https://github.com/erentercan/university-it-helpdesk/issues/4) | Dec 27 17:51:37 | [20e5260](https://github.com/erentercan/university-it-helpdesk/commit/20e5260938dd0b0ae6a65315fad63887b0fd3197), Dec 30 14:33:50 | **Open** | age 92.59 h | work age 23.89 h |

Mean completed proxy cycle = 56.93 h; sample size 2. Throughput in the fixed Dec 27 00:00 UTC–Dec 31 14:27 UTC window = 2 closed implementation issues (#2, #3), not 3. Three implementation PRs merged in the same window. #4's code merge is not issue acceptance. #10 was created Dec 31 14:11:06, approximately 16 minutes old at snapshot and still Ready; no work-start transition claimed.

| PR | Opened UTC | Merged UTC | Open-to-merge |
| --- | --- | --- | ---: |
| [#5](https://github.com/erentercan/university-it-helpdesk/pull/5) | Dec 27 18:43:12 | Dec 30 22:25:13 | 75.70 h |
| [#6](https://github.com/erentercan/university-it-helpdesk/pull/6) | Dec 29 10:12:29 | Dec 30 23:48:25 | 37.60 h |
| [#7](https://github.com/erentercan/university-it-helpdesk/pull/7) | Dec 30 14:37:31 | Dec 31 13:25:54 | 22.81 h |

Mean PR open-to-merge 45.37 h (n=3). The bottleneck was integration/dependency and review/release gating: #6 was opened while #5 was still unresolved, and #7 was opened while #6 was pending; #5's opening-to-merge was 75.70 h. #7 merged 13.62 h after #6; no inferred active work duration or individual productivity comparison. #4's acceptance remains an observable bottleneck. Public issue timeline source: [#2](https://api.github.com/repos/erentercan/university-it-helpdesk/issues/2/timeline), [#3](https://api.github.com/repos/erentercan/university-it-helpdesk/issues/3/timeline), [#4](https://api.github.com/repos/erentercan/university-it-helpdesk/issues/4/timeline), [#10](https://api.github.com/repos/erentercan/university-it-helpdesk/issues/10/timeline); PR timestamps from GitHub PR metadata; commits from Git history.

## Recorded improvement discussions and demonstrated changes

These are actual asynchronous review/coordination records, not weekly meeting minutes. No recurring team retrospective attendance is asserted.

| Improvement | Before / documented discussion | Action / verified after |
| --- | --- | --- |
| Isolate tests to protect developer database | [Hasan's AI-assisted review, Dec 29 10:19 UTC](https://github.com/erentercan/university-it-helpdesk/pull/5#pullrequestreview-6543347646): test host used default SQLite file, risking contamination. | [Eren's fix and discussion](https://github.com/erentercan/university-it-helpdesk/pull/5#issuecomment-8187774855), [401c74d](https://github.com/erentercan/university-it-helpdesk/commit/401c74d), temporary DB per test plus actual cleanup/isolation regression. [Re-review Dec 29 13:56](https://github.com/erentercan/university-it-helpdesk/pull/5#pullrequestreview-6545885717), [CI 52535137988](https://github.com/erentercan/university-it-helpdesk/actions/runs/52535137988) 10/10 tests passed; source and output checked. |
| Make dependent integration and evidence traceability explicit | [#6 integration coordination, Dec 29 11:26 UTC](https://github.com/erentercan/university-it-helpdesk/pull/6#issuecomment-8183924845): local 18/18, no known exact-head CI, stacked on #5; log mapping needed. | [Evidence mapping](https://github.com/erentercan/university-it-helpdesk/pull/6#issuecomment-8184008548), commit 6538ffc; after #5 merge retargeted to main, [fresh 19/19 integration output](../evidence/TDD/ticket-list-dashboard-main-integration.md), [exact head/main CI 52853099402](https://github.com/erentercan/university-it-helpdesk/actions/runs/52853099402), Berke's recorded [approval](https://github.com/erentercan/university-it-helpdesk/pull/6#pullrequestreview-6567491141) before merge. #7 integrated #6, added regression and [post-merge CI](https://github.com/erentercan/university-it-helpdesk/actions/runs/52972800242) passed 24/24. |

Open process improvement: #7's review was recorded **after** merge, per [Eren's retrospective review](https://github.com/erentercan/university-it-helpdesk/pull/7) and #4 discussion. Require an attributable current-head review and CI before each future merge. Additional regular improvement discussions and a verified team agreement on policies must be recorded when they occur; do not invent them.

## Model validation

Five source models in [UML-MODELS.md](UML-MODELS.md) were compared against the draft SRS and actual main source: Program.cs, Ticket.cs, CreateTicketModel, TicketsModel, DashboardModel, TicketRepository and TicketWorkflow. Original class source failed PlantUML generation at the database declaration. Replaced it with a database-stereotyped class, added actual bound form input, clarified separate detail endpoint, and corrected layout. Staff authorization covers well-formed commands; framework binding may reject malformed requests earlier. No app source changed. All five corrected PlantUML sources generated SVGs successfully, then PNG previews were inspected. Renderer: PlantUML 1.2025.10, Graphviz 2.42.4; run locally using `java -jar plantuml.jar -tsvg -failfast2 docs/uml/*.puml`. No external diagram-rendering service, no real data. The source, diagrams and coverage mapping still require team review and subsequent approved requirement updates.

## Re-review and integration update

After Eren applied the #8 review findings at head f85f20d (commits 4b8b91b and f85f20d), extracted and rendered all five revised embedded PlantUML sources locally without error. Reconciled #13 with the latest documentation base: retained Eren’s complete SRS routing/binding clarifications and the rendered model files; the denied-close sequence and state diagram now explicitly limit 403 to well-formed requests reaching the handler. No application code changes. The corrected #13 diagrams were rendered again, and the changed previews visually checked.

## Remaining acceptance steps
- Team review the models/report, agree workflow policy, and record genuine ongoing improvement discussions (not retroactive fabricated history).
- Reconcile approved changes from #9 and #4 with UML/SRS and rerender; do not implement or imply unapproved policy.
- Recheck board state and metrics at final submission. #10 stays open until reviewed and agreed.

## Dated follow-up — 1 January 2027

**Observation: 15:44 UTC (18:44 Türkiye).** Read-only revisit of the same [live board, View 1](https://github.com/users/erentercan/projects/1/views/1), with no filter applied. Current main at this check: [315b5d2](https://github.com/erentercan/university-it-helpdesk/commit/315b5d2e9c413197823ad4a0e80b05a71b94b5bb). The 31 December snapshot above is preserved as the contemporaneous baseline, not overwritten or backdated.

| Column | Displayed count | Displayed limit | Cards |
| --- | ---: | ---: | --- |
| Backlog | 0 | — | — |
| Ready | 4 | — | #9 Eren, #10 Hasan, #11 Berke, #12 Eren |
| In Progress | 1 | 2 | #4 Berke |
| Review | 0 | 1 | — |
| Done | 2 | — | #2 Eren, #3 Hasan |

The board still shows exactly the previous counts and card placement. Both **displayed** WIP limits are satisfied, but the board is stale relative to repository activity: #13 and #14 merged to main, #17 merged to main for #4/#12, and #18 merged into #16. #15 and #16 are open review/integration work while their linked issues are still Ready. The snapshot cannot establish actual concurrent work or historical WIP compliance. Do not treat the displayed spare capacity as assurance of work availability. Reconcile card statuses with teammates and record blocking reasons rather than moving other owners' cards or prematurely closing issues. No board changes were made during this check.

### Updated delivery measurements

Same definitions as the initial snapshot, UTC elapsed calendar time, not person-hours. Fixed observation window: 27 December 00:00 UTC–1 January 15:44 UTC. The verified issue metadata still shows only #2 and #3 closed, so **issue throughput remains 2**, and the mean commit-to-issue-closure proxy remains **56.93 h (n=2)**. Active issue #4 is **117.87 h** old from issue creation and **49.17 h** from first attributable implementation/test commit; #9–#12 are each approximately **25.55 h** old from issue creation. #10 being Ready is a board observation, not proof that work has not occurred.

| PR | Opened UTC | Merged UTC or observation | Interval | Destination / status |
| --- | --- | --- | ---: | --- |
| [#8](https://github.com/erentercan/university-it-helpdesk/pull/8) | Dec 31 13:29:08 | Dec 31 15:13:05 | 1.73 h | main |
| [#13](https://github.com/erentercan/university-it-helpdesk/pull/13) | Dec 31 14:29:51 | Dec 31 17:29:23 | 2.99 h | main |
| [#14](https://github.com/erentercan/university-it-helpdesk/pull/14) | Dec 31 15:47:33 | Dec 31 18:02:53 | 2.26 h | main |
| [#17](https://github.com/erentercan/university-it-helpdesk/pull/17) | Jan 1 13:25:24 | Jan 1 14:30:35 | 1.09 h | main |
| [#18](https://github.com/erentercan/university-it-helpdesk/pull/18) | Jan 1 14:29:27 | Jan 1 15:23:39 | 0.90 h | stacked into PR #16, **not** main |
| [#15](https://github.com/erentercan/university-it-helpdesk/pull/15) | Jan 1 12:41:39 | open at observation | age 3.04 h | main target, interim evidence |
| [#16](https://github.com/erentercan/university-it-helpdesk/pull/16) | Jan 1 13:03:50 | open at observation | age 2.67 h | main target, CR-03 candidate |

These intervals are from GitHub PR timestamps. Across the full window, 4 implementation PRs (#5, #6, #7, #17) merged to main, mean open-to-merge **34.30 h (n=4)**. Eight total PRs merged to main if scaffold #1, documentation #8/#13 and DevOps #14 are included (the eight IDs are #1, #5, #6, #7, #8, #13, #14, #17). Since the 31 December observation, four new main merges (#8/#13/#14/#17) averaged **2.02 h (n=4)**; these mixed-scope changes are not directly comparable to the earlier larger implementation PRs. #18 is one separate stacked merge; #15/#16 were open at this observation and neither counts as delivered to main. No claim of improved team productivity is inferred from differing scope.

**Bottleneck and response:** #4 remains open despite #7 and #17 merged, because acceptance and real read/ownership/reopening decisions remain unresolved. #15's audit tracks the fifth grouped TDD cycle, and #16 needs the final review/integration decision. The [dated SR-05 scope proposal](https://github.com/erentercan/university-it-helpdesk/issues/12#issuecomment-8283194851) and [deadline coordination](https://github.com/erentercan/university-it-helpdesk/issues/12#issuecomment-8284608252) show an explicit dependency on scope confirmation, not an executed fifth cycle. Prioritize resolving these dependencies and board reconciliation before pulling further unrelated work. The original entry/exit, WIP and blocked-work policy remains a proposal awaiting team agreement.

### Additional actual asynchronous improvement evidence

| Improvement | Before / discussion | Demonstrated change |
| --- | --- | --- |
| Verify current-state and pre-merge review discipline | The earlier #7 retrospective review identified a review-after-merge weakness (see above). #17's Red test demonstrated an invalid stored assignee could advance state (24 pass, 3 fail). | [Eren's attributable assisted technical review/approval at 14:29:54 UTC](https://github.com/erentercan/university-it-helpdesk/pull/17#pullrequestreview-6583953511) preceded the 14:30:35 merge. [Refactor CI](https://github.com/erentercan/university-it-helpdesk/actions/runs/53145081747) passed 27/27 with recovery/package; [post-merge main CI](https://github.com/erentercan/university-it-helpdesk/actions/runs/53152121780) passed 27/27 and rollback. The guarded update uses the allowed technician IDs. This records a concrete improved gate on #17, not blanket compliance or unaided human inspection. |
| Coordinate requirement changes with models and the integrated candidate | [Eren's CR-03 issue #10 request](https://github.com/erentercan/university-it-helpdesk/issues/10#issuecomment-8281825698) identified model drift and specified unchanged pending CR-02 scope. | [#18](https://github.com/erentercan/university-it-helpdesk/pull/18) updated three source/SVG pairs and the model guide; five rendered diagrams visually inspected, 27/27 independent Release tests. [Eren's assisted review/approval at 15:20:58 UTC](https://github.com/erentercan/university-it-helpdesk/pull/18#pullrequestreview-6584213644) preceded the 15:23:39 stacked merge. [Combined #16 CI](https://github.com/erentercan/university-it-helpdesk/actions/runs/53158306401) on synthetic merge 95c207b (d14ce98 into 315b5d2) passed 30/30, recovery/package. [Hasan's technical review](https://github.com/erentercan/university-it-helpdesk/pull/16#pullrequestreview-6584269224) independently reproduced 27/27 and 30/30 plus isolated legacy migration, real form/antiforgery, list ordering and persistence checks. #16 remains open; CR-01/02 and stakeholder follow-up are not accepted. |
| Make evidence status and baseline scope explicit | [Berke's #15 technical review](https://github.com/erentercan/university-it-helpdesk/pull/15#pullrequestreview-6583588567) found stale status and separated measured baseline coverage from the candidate. | [Eren's response](https://github.com/erentercan/university-it-helpdesk/pull/15#issuecomment-8283261117) updated the audit/index/description, then [Berke's interim approval at 15:43:12 UTC](https://github.com/erentercan/university-it-helpdesk/pull/15#pullrequestreview-6584319433) verified four grouped cycles and the baseline coverage/fault record. #15 still awaits integration and #12's fifth cycle remains open. |

These are actual issue/PR discussions and technical improvements, not fabricated meetings or a demonstrated recurring retrospective cadence. Final team agreement, genuine regular improvement discussions, independent human requirements review and stakeholder acceptance are still separate obligations. The team should reconcile cards and revisit the snapshot at delivery rather than label all issues Done on the basis of code tests alone.
