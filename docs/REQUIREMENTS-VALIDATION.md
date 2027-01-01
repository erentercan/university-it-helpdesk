# Requirements elicitation, validation and change register

**Version 0.3 — 1 January 2027. External feedback and priority-design confirmation recorded; full SRS approval pending.**

## 1. Evidence and method

| Technique | Actual status | Findings / requirement candidates |
| --- | --- | --- |
| Document analysis of proposal, course guide, issues #2–#4 and source | Performed for SRS v0.2 | Creation, categories, persistence, staff workflow and dashboard are defined; real identity, ownership, deadlines, reopening and read policy need clarification |
| Guided prototype evaluation | Eren executed the integrated Windows acceptance session; [evidence](../evidence/tests/manual-acceptance-2026-12-31.md) | The four-state workflow works in the simulated context; staff actions are API-only, not a browser workflow |
| Direct stakeholder interview/prototype review | Conducted 2027-01-01, as reported by Eren | Tarık Bozğan used the local prototype and provided feedback; see session record below |
| External requirements inspection | Reported AI-assisted inspection by the same external participant | No issues reported; criterion-level evidence and independent human review remain pending |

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

Eren reported the following actual interaction on 2027-01-01. The external participant is a simulated stakeholder, not a real university IT representative. Name use was authorized by Eren. No exact session time, task duration or detailed task sequence was supplied. Weekly contact remains planned, not claimed.

| Date/time | Participant and role | Method and question IDs | Actual finding | Decision / rationale | Linked issue / next check |
| --- | --- | --- | --- | --- | --- |
| 2027-01-01 | Tarık Bozğan, external simulated stakeholder; Eren, facilitator | Prototype use and direct feedback, followed by structured choices (Q1, Q3–5, Q8) | Student should see own tickets only; both student and IT staff may reopen when a problem persists, without numerical limit; urgent tickets should appear first and be highlighted; resolution note not mandatory; better design low priority | Tarık liked the proposed Normal/Urgent design, as reported by Eren. Other detailed rules and team approval pending. | [Feedback](https://github.com/erentercan/university-it-helpdesk/issues/9#issuecomment-8281539744), [follow-up](https://github.com/erentercan/university-it-helpdesk/issues/9#issuecomment-8281561793), [confirmation](https://github.com/erentercan/university-it-helpdesk/issues/9#issuecomment-8281587539) |
| 2027-01-01 | Same external participant | Reported AI-assisted requirements inspection | No issues reported | No review transcript, criterion-level findings or independent human inspection evidence supplied. Not blanket approval. | #9 |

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

### Genuine reported change requests — 2027-01-01

| Change | Previous rule | Requested revision / acceptance criteria | Status and impact |
| --- | --- | --- | --- |
| CR-01 | Shared synthetic ticket reads (SR-04–07) | Students see only their own tickets; another student's record must not appear in list/detail. Identity, staff access and dashboard policy require design confirmation. | Requested, pending scope/approval; identity and authorization dependency. |
| CR-02 | Forward-only workflow, Closed terminal (SR-10–11) | Students and IT staff may reopen when problem persists, no numerical limit. Proposed Closed to Open, staff or owning requester only; transition, retained assignment and identity details need confirmation. | Requested, pending implementation and detailed policy. |
| CR-03 | All matching tickets ordered newest first, ID tie-break (SR-05) | Normal/Urgent choice at creation; older Urgent precedes newer Normal, visible text and color, existing tickets Normal. Proposed engineering defaults: omitted priority Normal, invalid values rejected, preserve category/status filters and within-priority ordering. | Design liked by Tarık per Eren, 2027-01-01; test-first implementation authorized to proceed for review. Red 24 pass/3 fail, Green 27 pass, Refactor 27 pass in CI; Eren reports 27/27 on Windows. [PR #16](https://github.com/erentercan/university-it-helpdesk/pull/16). [Developer browser display verified](../evidence/tests/priority-browser-2027-01-01.md); peer review and stakeholder follow-up pending. Affects SR-01–05, FS-01, SC-02, data model and class diagram. |

Response deadlines, escalation, closure authority, reassignment and NFR thresholds remain unresolved; no decisions attributed to the participant beyond the actual reported answers.

Known engineering change (not counted as a product requirement change): Hasan identified shared developer database contamination in PR #5; isolation fix and regression test were added and verified in CI. Preserve the actual review history. The SRS v0.2 consolidation is documentation, not a substitute for two genuine product changes.

## 6. Next action

Record team review of CR-03; SRS and UML revised (PR #18 merged into PR #16 after review), and obtain follow-up feedback on the actual priority feature. Confirm remaining policies and NFRs. An independent human requirements review remains required. Prepared with ChatGPT assistance; no simulated stakeholder testimony has been generated.
