# Semester project delivery checklist

Status snapshot: 2026-12-31. The following is a proposed work plan, not a claim that the entire semester project is finished. Confirm against the instructor's assignment and stakeholder feedback.

| Work package | Status | Proposed coordination |
| --- | --- | --- |
| Core ticket creation, list/dashboard, workflow APIs | Merged (#5, #6, #7); 24/24 post-merge CI tests | All |
| Manual integrated acceptance evidence | Guided Windows session recorded; core scenarios passed; status-filtered list per transition not manually inspected | Eren + another student |
| Requirements/SRS | [SRS v0.2 draft](SRS.md): 6 user requirements, 12 functional system requirements, 4 measurable NFR targets, two form specifications, decision table, three scenarios; team/client validation pending | Eren |
| UML | [Five UML model sources drafted](UML-MODELS.md); [rendered and technically inspected](UML-MODELS.md), team review before final export | Hasan |
| TDD/evidence audit | Existing genuine Red/Green and some Refactor records; map at least five complete representative cycles, at least one per member; do not fabricate missing history | All |
| DevOps delivery | CI build/test verified; Docker packaging, independent setup, deployment and rollback/recovery demonstration pending | Berke |
| Kanban/process | [Observed board, measured flow and two verified improvements](KANBAN-FLOW.md); team policy/continued discussions and final refresh pending | Hasan + all |
| Client/stakeholder work | [Validation register](REQUIREMENTS-VALIDATION.md) prepared; direct stakeholder interaction, actual weekly/independent feedback and two genuine requirement changes (one implemented rule) pending | All |
| Final report and presentation | Pending; all deliverables in English; include evidence links and actual AI assistance disclosure | All |

See the [evidence index](EVIDENCE-INDEX.md) for source links and limitations.

## Immediate gates

1. Eren inspected three workflow files with technical assistance and recorded a retrospective review on #7. Do not claim pre-merge review. Confirm the independent review record for #5 and retain actual chronology.
2. Team/client role-player validates staff closing, reassignment and ownership rules and read visibility/dashboard policy; record decisions on #4 and #3. Agree whether browser workflow controls are required for the MVP (currently API-only).
3. Review the actual manual results in [INTEGRATION-VERIFICATION.md](INTEGRATION-VERIFICATION.md), complete any outstanding list checks if required, and obtain stakeholder validation before closing #4.
4. Complete documentation, remaining test evidence and Docker delivery through short-lived branches and peer-reviewed PRs. Preserve genuine failures, changes and feedback.
5. Review the instructor's exact rubric and submit only claims supported by actual evidence. No real student data or credentials.

Proposed owners are coordination suggestions and require team agreement. This draft was prepared with ChatGPT assistance; implementation and verification assistance should be documented accurately in the final report.
