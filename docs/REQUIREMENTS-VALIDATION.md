# Requirements elicitation, validation and change register

**Version 0.2 — 31 December 2026. Draft; no client approval recorded.**

## 1. Evidence and method

| Technique | Actual status | Findings / requirement candidates |
| --- | --- | --- |
| Document analysis of proposal, course guide, issues #2–#4 and source | Performed for SRS v0.2 | Creation, categories, persistence, staff workflow and dashboard are defined; real identity, ownership, deadlines, reopening and read policy need clarification |
| Guided prototype evaluation | Eren executed the integrated Windows acceptance session; [evidence](../evidence/tests/manual-acceptance-2026-12-31.md) | The four-state workflow works in the simulated context; staff actions are API-only, not a browser workflow |
| Direct stakeholder interview/prototype review | Pending; select an agreed simulated-client role-player and record actual interaction | Validate authorization, scope and operational rules below |
| Independent requirements review | Pending; arrange another team/instructor/agreed role-player | Review clarity, feasibility, testability and gaps against the course guide |

The team must record actual dates, participants, roles, questions/observations, findings and decisions. Eren's own acceptance testing does not substitute for direct stakeholder elicitation or independent requirements review.

## 2. Interview / role-player review script

Show the prototype and the SRS. Ask open questions before suggesting the current implementation. These are questions, not recorded answers.

| Question ID | Question and reason | Affected requirements | Current assumption / decision needed |
| --- | --- | --- | --- |
| Q1 | Who may view a particular ticket, and who may see all workload counts? How should a requester identify their own ticket? | UR-02/06, SR-04–07 | Current shared synthetic reads; choose privacy/read policy and implementation scope |
| Q2 | Who may assign or reassign a technician, and until which state? Must the assigned technician be the one performing work? | UR-04, SR-08–11 | Both staff roles, Open only, no ownership restriction |
| Q3 | What constitutes a resolution? Who may mark it Resolved or confirm closure? Is a resolution note necessary? | UR-05, SR-08/10–12, FS-02 | Both staff roles can resolve/close; proposal example says only authorized technician resolves. Resolve ambiguity; no resolution note currently |
| Q4 | When may a closed ticket be reopened, and how many times? | UR-05, SR-10–11 | Currently never; confirm or change |
| Q5 | Which categories or priorities require faster response? What clock starts the deadline, what stops it, and what happens on breach? | SR-03/07/10, NFR-01 | No deadline/priority/escalation implementation; agree a bounded rule or document accepted deferral, given Topic 4 |
| Q6 | Can staff use the API demonstration, or must assignment and status controls appear in the browser? Is category editing needed after creation? | UR-01/03/04/05 | Creation-time classification and API-only workflow; confirm usability expectations |
| Q7 | What realistic data size, response time, reliability and usability goals should the project demonstrate? | NFR-01–04 | Draft measurable thresholds in SRS, not approved |
| Q8 | After using the prototype, what is the most important change and why? What would you defer to protect the MVP? | All | Record actual request, decision authority and acceptance criterion |

## 3. Actual meeting / feedback record

No completed stakeholder session is evidenced in this register yet. Add one row after each genuine interaction; weekly contact is the plan, not a claimed event.

| Date/time | Participant and role | Method and question IDs | Actual finding | Decision / rationale | Linked issue / next check |
| --- | --- | --- | --- | --- | --- |
| Pending | Designated simulated-client role-player (not yet named) | Interview + prototype walkthrough | Pending | Pending | #4, #3, SRS |
| Pending | Independent reviewer (not yet named) | Requirements inspection | Pending | Pending | SRS |

Validation checklist for the reviewers: validity (real goal); consistency (proposal vs staff policy); completeness (failure and boundary rules); realism (scope/time); verifiability (measures and outcomes); comprehensibility (plain terms); traceability (source, code, tests, issue). Record actual finding and resolution for each; no blanket approval.

## 4. Requirement ambiguity and decision candidates

- P's example says an authorized IT technician resolves a ticket; the current implementation allows Technician or Manager. The broader staff behavior was implemented but not validated. Ask the client to choose the operational policy before calling this a resolved ambiguity.
- Shared reads and administrator workload goals conflict with requester privacy. The prototype intentionally contains synthetic data; decide and record a scope boundary before real-user use.
- Reopening limits, resolution criteria and response deadlines are explicitly named by the course topic. Current lifecycle is forward-only with no deadline or resolution evidence. Validate these rules, then either implement a bounded policy or explicitly document the agreed limitation.

## 5. Change management

Record each genuine request: ID, date, requester, reason, original and revised statement, affected requirements/tests/code/UML, impact, decision authority/date, acceptance criteria, implementation status and links to PR/test evidence. Two meaningful product requirement changes are required, including one that changes an implemented rule. No request is invented or backdated.

| Candidate ID | Origin / reason | Affected requirements | Proposed impact | Decision / implementation |
| --- | --- | --- | --- | --- |
| CAND-01 | SRS analysis found unresolved closure/ownership ambiguity (Q2/Q3) | UR-04/05, SR-08–12 | If role-player requests a changed closure rule, write failing revised expectation, implement minimal behavior, rerun regression suite, revise decision table/UML | Not a client request or approved change; awaiting actual feedback |
| CAND-02 | Course Topic 4 identifies deadlines and priority escalation (Q5) | SR-03/07/10, state model | If role-player requests a deadline policy, specify clock, exact boundaries, tests with controlled clock and implications for dashboard | Proposed discussion only; not approved or implemented |

Known engineering change (not counted as a product requirement change): Hasan identified shared developer database contamination in PR #5; isolation fix and regression test were added and verified in CI. Preserve the actual review history. The SRS v0.2 consolidation is documentation, not a substitute for two genuine product changes.

## 6. Next action

Arrange a short real role-player session, obtain actual feedback, log decisions in GitHub issues and update the SRS version with trace links. Assign the change implementation only after the decision is recorded. An independent student/instructor review remains required. Prepared with ChatGPT assistance; no simulated stakeholder testimony has been generated.
