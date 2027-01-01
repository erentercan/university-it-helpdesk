# Semester project delivery checklist

Status snapshot: 1 January 2027. Verified merged application revision [main fc6d992](https://github.com/erentercan/university-it-helpdesk/commit/fc6d9927a13e02c69b04d46a99b486f170b37729), [CI 53167484289](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484289) and [NFR 53167484326](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484326). It includes both #20/#21 and has the exact same tree as the independently measured combined run (33/33, NFR-01–03, core coverage 97.46%). [Actual results](../evidence/tests/combined-delivery-verification-2027-01-01.md). This evidence refresh is documentation only; human acceptance, final submission and any explicit release tag remain separate.

| Work package | Status | Owner |
| --- | --- | --- |
| Core application | Main includes creation/list/dashboard/workflow, invalid-assignee guard, #16 priority and subsequently [#21 UTC normalization](https://github.com/erentercan/university-it-helpdesk/commit/b31ae7ec0b1ca4db4db047332becf85d167994ed) after [current-head review](https://github.com/erentercan/university-it-helpdesk/pull/21#pullrequestreview-6584683342); candidate and post-merge main CI 33/33; #20 merged into verified application main fc6d9927 | All |
| Integration | #16/#17 main CI 30/30; #21 current-main CI 33/33 + recovery/package; all candidates independently 33/33 on ecaf4758; #21 main CI 53167428977 passed 33/33; integrated main [53167484289](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484289) passed 33/33 and recovery/package | All |
| SRS and UML | SRS/priority UML merged with #16/#18; full stakeholder validation pending | Eren / Hasan |
| TDD | Five complete grouped cycles evidenced; #21 Red/Green/Refactor captured, current-head 33/33 CI confirmed; refreshed review and main merge recorded, integrated main CI 33/33 | All |
| Coverage and fault | Baseline 97.67% and independently measured combined candidate 97.46% seven-file core lines; isolated fault detected, restored 24/24, clean worktree removed | Eren |
| DevOps | Private Docker, versioned artifacts, recovery and second-student Windows setup verified; exact fc6d9927 [TRX](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484289/artifacts/18412267520), [recovery](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484289/artifacts/18413131240), [image](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484289/artifacts/18413166127) | Berke |
| Kanban | Dated snapshots and improvements merged #19; board reconciliation and team policy/cadence remain incomplete | Hasan / All |
| NFR | Three technical measures passed both local candidate and exact-main [NFR run](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484326): main p95 10.715/1.041ms, routes 100/100 within 500ms, restart 20/20, forbidden unchanged 12/12; [NFR-04 reported timings](../evidence/tests/nfr-04-usability-2027-01-01.md) 3/3 within 180 s; exact protocol setup and independent observation unverified; agreed student-PC latency validation pending | Eren / All |
| Stakeholder | Reported external simulated stakeholder session, three requests recorded; CR-03 merged on main; read privacy/reopen/deadline policy and independent human review unresolved | Eren / All |
| Final report/demo | [Final report](FINAL-REPORT.md), [demo runbook](FINAL-DEMO.md); updated with verified application revision and matching evidence; documentation review/submission/access/release decision pending | All |

## Final integration gate

1. #16, #21 and #20 have merged; #21 and #20 current-head assisted approvals are recorded. [Integrated main CI](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484289) passed 33/33 plus recovery/package; [main NFR](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484326) passed the three technical checks.
2. The report pins application revision fc6d9927, matching public CI artifacts and exact-tree independent coverage. After merging the documentation-only refresh, verify its new CI and preserve application provenance.
3. Review this evidence index/report and retain actual dates, AI assistance, unresolved client decisions and the separately reported NFR-04 observations. Do not backdate or invent reviews.
4. Pin the reviewed source revision, verify instructor access, submit report, presentation and repository link. Retain actual AI-use disclosure and pre-merge review exception for #7.

See [evidence index](EVIDENCE-INDEX.md). Synthetic data only; no public exposure or production authentication claim.
