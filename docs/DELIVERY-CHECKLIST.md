# Semester project delivery checklist

Status snapshot: 2026-12-31. The following is a proposed work plan, not a claim that the entire semester project is finished. Confirm against the instructor's assignment and stakeholder feedback.

| Work package | Status | Proposed coordination |
| --- | --- | --- |
| Core ticket creation, list/dashboard, workflow APIs | Merged (#5, #6, #7); 24/24 post-merge CI tests | All |
| Manual integrated acceptance evidence | Run sheet prepared; actual execution pending | Eren + another student |
| Requirements/SRS | Proposal and issue criteria available; consolidate 6 user requirements, 12 system requirements, 4 measurable NFRs, two form specifications, decision table, three scenarios | Eren |
| UML | Use case, class, two sequence diagrams (one failure path), state diagram pending | Hasan |
| TDD/evidence audit | Existing genuine Red/Green and some Refactor records; map at least five complete representative cycles, at least one per member; do not fabricate missing history | All |
| DevOps delivery | CI build/test verified; Docker packaging, independent setup, deployment and rollback/recovery demonstration pending | Berke |
| Kanban/process | Verify board status, WIP, actual cycle time/throughput/age/bottleneck, defect analysis and process improvements | Hasan + all |
| Client/stakeholder work | Real or explicitly simulated client; two elicitation methods including direct interaction; weekly/independent feedback, two genuine requirement changes (one implemented rule) | All |
| Final report and presentation | Pending; all deliverables in English; include evidence links and actual AI assistance disclosure | All |

## Immediate gates

1. Eren personally reviews PR #7's merged changes and records actual findings as a retrospective review. Do not claim that it occurred before merge. Confirm the independent review record for #5 as well.
2. Team/client role-player validates staff closing, reassignment and ownership rules and read visibility/dashboard policy; record decisions on #4 and #3. Agree whether browser workflow controls are required for the MVP (currently API-only).
3. Run the manual scenarios in [INTEGRATION-VERIFICATION.md](INTEGRATION-VERIFICATION.md) and record genuine evidence. Confirm issue #4's acceptance before closing it.
4. Complete documentation, remaining test evidence and Docker delivery through short-lived branches and peer-reviewed PRs. Preserve genuine failures, changes and feedback.
5. Review the instructor's exact rubric and submit only claims supported by actual evidence. No real student data or credentials.

Proposed owners are coordination suggestions and require team agreement. This draft was prepared with ChatGPT assistance; implementation and verification assistance should be documented accurately in the final report.
