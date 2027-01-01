# University IT Help Desk System

Software Engineering semester project: a local, synthetic-data help-desk prototype using ASP.NET Core, SQLite, xUnit, GitHub Actions and Docker. Browser ticket creation, priority, list/filter and dashboard are supported; staff assignment/status use Development-only demo-role APIs. Not production authentication; do not expose public ticket data or use real student records.

Verified integrated application and measurement revision: [fc6d9927a13e02c69b04d46a99b486f170b37729](https://github.com/erentercan/university-it-helpdesk/commit/fc6d9927a13e02c69b04d46a99b486f170b37729). [Main CI](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484289) passed 33/33 and rollback/package; [technical NFR run](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484326) passed restart, forbidden-write and hosted-runner latency checks. [Reported usability](evidence/tests/nfr-04-usability-2027-01-01.md): 3/3 participants within three minutes; protocol setup and independent observation not documented. Stakeholder acceptance remains unresolved.

Post-#22 [main CI](https://github.com/erentercan/university-it-helpdesk/actions/runs/53168694464) and [NFR](https://github.com/erentercan/university-it-helpdesk/actions/runs/53168694100) also passed on 2e48a59.

## Start here

- [Final delivery report](docs/FINAL-REPORT.md)
- [Final demonstration runbook](docs/FINAL-DEMO.md)
- [Evidence index](docs/EVIDENCE-INDEX.md) and [delivery checklist](docs/DELIVERY-CHECKLIST.md)
- [Development and local setup](docs/DEVELOPMENT.md)
- [Private Docker deployment and recovery](docs/DEPLOYMENT.md)
- [Requirements](docs/SRS.md), [UML models](docs/UML-MODELS.md) and [Kanban evidence](docs/KANBAN-FLOW.md)

[Repository CI history](https://github.com/erentercan/university-it-helpdesk/actions) contains versioned test, recovery and image artifacts. The pinned application revision is verified; no new release tag or submission is claimed by this README.
