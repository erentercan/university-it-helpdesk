# Semester project delivery checklist

Status snapshot: 1 January 2027. Evidence and incomplete acceptance are recorded separately; this is not a claim that all course criteria are met.

| Work package | Status | Owner |
| --- | --- | --- |
| Core application | Merged creation, list/dashboard, assignment/status and invalid-assignee correction; #16 priority and #21 timestamp candidate not yet merged | All |
| Integration | #16/#17 combined CI 30/30; final integrated run required after #21 | All |
| SRS and UML | SRS and priority model revision on #16; #18 stacked merge; full stakeholder validation pending | Eren / Hasan |
| TDD | Five complete grouped cycles evidenced; #21 local Red/Green/Refactor recorded and reviewed; final merge/CI pending | All |
| Coverage and fault | Baseline 97.67% seven-file core lines; isolated fault detected, restored 24/24, clean worktree removed | Eren |
| DevOps | Private Docker, versioned artifacts, recovery exercise and second-student Windows setup verified; final artifact must match submitted revision | Berke |
| Kanban | Dated snapshots and improvements merged #19; board reconciliation and team policy/cadence remain incomplete | Hasan / All |
| NFR | Three technical measures executed on hosted runner (#20); usability and agreed student-PC performance validation pending | Eren / All |
| Stakeholder | Reported external simulated stakeholder session, three requests recorded; CR-03 candidate implemented; read privacy/reopen/deadline policy and independent human review unresolved | Eren / All |
| Final report/demo | [Final report](FINAL-REPORT.md), [demo runbook](FINAL-DEMO.md); update with exact revision/tag and final results | All |

## Final integration gate

1. Obtain actual peer review decisions for #16 and #20, merge verified candidates. Retarget #21 after #16 and verify combined CI before merging.
2. Check main CI and NFR measurement, record exact SHA and artifact. Repeat coverage if reporting final-release coverage rather than baseline measurement.
3. Update report, evidence index and release notes with actual outcomes and limitations; do not backdate, invent reviews or treat unresolved client decisions as accepted.
4. Pin the reviewed source revision, verify instructor access, submit report, presentation and repository link. Retain actual AI-use disclosure and pre-merge review exception for #7.

See [evidence index](EVIDENCE-INDEX.md). Synthetic data only; no public exposure or production authentication claim.
