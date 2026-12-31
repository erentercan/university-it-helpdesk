# Project evidence index — interim baseline

Date: 31 December 2026. Source baseline for the verified integrated prototype: [b338870](https://github.com/erentercan/university-it-helpdesk/commit/b3388700004fe30b7b3187bf1d74682716d66ab0). This is not a final release tag.

| Evidence | Reference | Status |
| --- | --- | --- |
| Repository and Git history | [GitHub repository](https://github.com/erentercan/university-it-helpdesk) | Public; synthetic data only |
| Kanban | [Project board](https://github.com/users/erentercan/projects/1/views/1) | [Observed board, metrics and limits](KANBAN-FLOW.md); team policy confirmation pending |
| Requirements | [SRS v0.2](SRS.md), [validation register](REQUIREMENTS-VALIDATION.md), #2–#4 | Draft; direct stakeholder and independent review pending |
| UML | [Five model sources](UML-MODELS.md) | [Rendered and technically checked](UML-MODELS.md); team/client review pending |
| Creation / review | [PR #5](https://github.com/erentercan/university-it-helpdesk/pull/5) | Merged; delegated review disclosure preserved |
| List/dashboard | [PR #6](https://github.com/erentercan/university-it-helpdesk/pull/6) | Merged; review and CI history |
| Workflow | [PR #7](https://github.com/erentercan/university-it-helpdesk/pull/7), [rule table](REQ-02-03.md) | Merged; retrospective review, no pre-merge approval |
| TDD | [evidence/TDD](../evidence/TDD/), PR #5–#7 | Red/Green logs and selected Refactor logs; audit at least five complete representative cycles; do not count retrospective tests as test-first |
| CI | [.github/workflows/ci.yml](../.github/workflows/ci.yml), [main run 52972800242](https://github.com/erentercan/university-it-helpdesk/actions/runs/52972800242) | 24 passed, 0 failed; packaging/deploy and failure/recovery evidence pending |
| Independent local verification | [Windows result](../evidence/tests/main-windows-2026-12-31.md) | Eren's actual output, 24/24 |
| Manual acceptance | [Integration verification](INTEGRATION-VERIFICATION.md), [manual evidence](../evidence/tests/manual-acceptance-2026-12-31.md) | Guided core workflow passed; not independent client acceptance |
| Setup and operation | [DEVELOPMENT.md](DEVELOPMENT.md), [REQ-02-03.md](REQ-02-03.md) | Local development setup available; Docker, independent setup and rollback pending |
| Change requests, stakeholder feedback | [Validation/change register](REQUIREMENTS-VALIDATION.md) | No fabricated decisions; two genuine changes required |
| Defects, improvements and contributions | GitHub issue/PR history | Dedicated evidence audit and actual improvements pending |
| Final release, report and presentation | [Delivery checklist](DELIVERY-CHECKLIST.md) | Pending |

Update this index when evidence is produced, including exact release tag/revision, test runs, stakeholder decisions, defect records and process improvements. Ensure instructor access; do not treat a screenshot as a replacement for traceable history. Draft prepared with ChatGPT assistance.
