# Project evidence index — interim baseline

Updated: 1 January 2027. Source baseline for the verified integrated prototype: [b338870](https://github.com/erentercan/university-it-helpdesk/commit/b3388700004fe30b7b3187bf1d74682716d66ab0). Delivery baseline: [b10724a](https://github.com/erentercan/university-it-helpdesk/commit/b10724ab6c4b65e41cb8e3628e03d88f322dee9b). This is not a final release tag.

| Evidence | Reference | Status |
| --- | --- | --- |
| Repository and Git history | [GitHub repository](https://github.com/erentercan/university-it-helpdesk) | Public; synthetic data only |
| Kanban | [Project board](https://github.com/users/erentercan/projects/1/views/1) | [Observed board, metrics and limits](KANBAN-FLOW.md); team policy confirmation pending |
| Requirements | [SRS v0.2](SRS.md), [validation register](REQUIREMENTS-VALIDATION.md), #2–#4 | Draft; [reported external stakeholder session](https://github.com/erentercan/university-it-helpdesk/issues/9#issuecomment-8281539744); independent human review pending |
| UML | [Five model sources](UML-MODELS.md) | [Rendered and technically checked](UML-MODELS.md); team/client review pending |
| Creation / review | [PR #5](https://github.com/erentercan/university-it-helpdesk/pull/5) | Merged; delegated review disclosure preserved |
| List/dashboard | [PR #6](https://github.com/erentercan/university-it-helpdesk/pull/6) | Merged; review and CI history |
| Workflow | [PR #7](https://github.com/erentercan/university-it-helpdesk/pull/7), [rule table](REQ-02-03.md) | Merged; retrospective review, no pre-merge approval; [PR #17](https://github.com/erentercan/university-it-helpdesk/pull/17) adds verified invalid-assignee guard and recorded pre-merge approval |
| TDD | [evidence/TDD](../evidence/TDD/), PR #5–#7 | [Testing audit](TESTING-EVIDENCE.md): 5 complete grouped cycles including #16, #17 and #21; 4 historical Red–Green pairs and later shared refactor; final integration pending |
| CI | [.github/workflows/ci.yml](../.github/workflows/ci.yml), [main run 53013413010](https://github.com/erentercan/university-it-helpdesk/actions/runs/53013413010) | 24 passed, 0 failed; private delivery/recovery and versioned artifact verified |
| Independent local verification | [Windows result](../evidence/tests/main-windows-2026-12-31.md) | Eren's actual output, 24/24 |
| Manual acceptance | [Integration verification](INTEGRATION-VERIFICATION.md), [manual evidence](../evidence/tests/manual-acceptance-2026-12-31.md) | Guided core workflow passed; not independent client acceptance |
| Setup and operation | [DEVELOPMENT.md](DEVELOPMENT.md), [REQ-02-03.md](REQ-02-03.md) | [Docker setup](DEPLOYMENT.md); [independent Windows setup](https://github.com/erentercan/university-it-helpdesk/pull/14#issuecomment-8281098226), [supplemental evidence](https://github.com/erentercan/university-it-helpdesk/pull/14#issuecomment-8281124203), controlled CI rollback; #11 owner acceptance pending |
| Change requests, stakeholder feedback | [Validation/change register](REQUIREMENTS-VALIDATION.md) | [Three reported change requests and priority design](https://github.com/erentercan/university-it-helpdesk/pull/16); CR-03 verified on candidate branch; team review/merge and stakeholder follow-up pending |
| Defects, improvements and contributions | GitHub issue/PR history | [Test and defect audit](TESTING-EVIDENCE.md); [97.67% core line coverage](../evidence/tests/coverage-windows-2027-01-01.md), [fault detected and regression restored](../evidence/tests/fault-injection-windows-2027-01-01.md); five grouped cycles evidenced; final integration pending; [actual improvements](KANBAN-FLOW.md) |
| NFR | [Measurement script](../ops/measure_nfr.py), [run 53161464139](https://github.com/erentercan/university-it-helpdesk/actions/runs/53161464139) | 20/20 restart, 12/12 denied unchanged, hosted latency within 500 ms; usability unmeasured; final rerun required |
| Final release, report and presentation | [Final report](FINAL-REPORT.md), [demo runbook](FINAL-DEMO.md), [Delivery checklist](DELIVERY-CHECKLIST.md) | Draft prepared; final source and release tag pending |

Update this index when evidence is produced, including exact release tag/revision, test runs, stakeholder decisions, defect records and process improvements. Ensure instructor access; do not treat a screenshot as a replacement for traceable history. Draft prepared with ChatGPT assistance.
