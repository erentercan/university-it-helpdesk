# Software Requirements Specification — University IT Help Desk System

**Version 0.3 — 1 January 2027 | CR-03 candidate; team review pending**

Team: Eren Tercan, Hasan Hüseyin Demir, Berke Ozan. Method: Kanban. Implementation baseline: [main b338870](https://github.com/erentercan/university-it-helpdesk/commit/b3388700004fe30b7b3187bf1d74682716d66ab0). This is a retrospective consolidation of the proposal, issue criteria, implemented code and observed tests, not a claim that all requirements were approved before development. The educational SRS follows section 3–4 of the course guide; no formal standards certification is claimed.

## 1. Purpose, scope and feasibility

The simulated University IT Department needs a small shared system to record technical problems, classify them, allocate work and see completion. A successful MVP supports creation, viewing/classification at submission, assignment, guarded status changes and a workload dashboard. The current application is a local synthetic-data prototype; it does not implement real identity, individual requester visibility, staff ownership checks or browser workflow controls. Classification is currently a category chosen at creation, not post-creation editing. Email, live chat, AI diagnosis and external university integrations are excluded by the proposal. Reopening, response deadlines, resolution evidence and escalation require explicit domain decisions (course Topic 4); they must not be assumed to be implemented or silently removed.

C#/.NET 10, ASP.NET Core Razor Pages, HTML/CSS, SQLite, xUnit and GitHub Actions suit the three-person team's existing code and time constraints. No external university data or services are required. Private Docker delivery and recovery have been verified (PR #14). Deployment must remain private with synthetic data until access controls are validated.

## 2. Stakeholders and glossary

| Stakeholder | Goal / concern | Proposed authority / contact |
| --- | --- | --- |
| Simulated University IT Department (client) | Reliable, traceable support workflow within the course scope | Designated role-player approves requirements and changes; Tarık Bozğan provided simulated-stakeholder feedback on 1 January; weekly availability not yet recorded |
| Students and staff (requesters) | Submit clear requests and understand progress; privacy of submitted data | Provide prototype feedback; no staff-write rights |
| IT technicians (operators) | Find, assign and resolve work without invalid transitions | Validate operational rules and practical workflow |
| IT manager | Accurate workload overview, controlled assignment and closure | Proposed policy decision owner for closure, ownership, deadlines and escalation |
| University administration (affected non-user) | Reliable service and responsible data handling | Provide oversight expectations; no direct system access assumed |

Conflict to negotiate: convenient shared visibility versus requester privacy; broad staff permissions versus accountability to an assigned technician. The prototype resolves neither production policy. Contact arrangement proposed in the proposal: approximately weekly simulated-client feedback and at least one independent requirements review by an instructor/another team/agreed role-player. No meeting or interview is claimed until recorded.

**Glossary:** Ticket = a saved support request with unique ID. Requester = submitter role; Technician/Manager = synthetic staff roles. Assignee = synthetic technician identifier, not the operator identity. Open = awaiting work; In Progress = work started; Resolved = issue handled; Closed = final state. UTC = time standard used for creation timestamps. CI = continuous integration. MVP = minimum viable product.

## 3. Sources, elicitation and classification

Sources: P = team Project Proposal (initial REQ-01/02/03); I2/I3/I4 = GitHub issues [#2](https://github.com/erentercan/university-it-helpdesk/issues/2), [#3](https://github.com/erentercan/university-it-helpdesk/issues/3), [#4](https://github.com/erentercan/university-it-helpdesk/issues/4); C = observed source at b338870; T = [automated and manual verification](INTEGRATION-VERIFICATION.md); G = course guide Topic 4 and requirements criteria; D = draft analysis/proposed target.

Document analysis (performed): P establishes the five capabilities and three initial requirements; issue criteria expand validation, persistence, lists, workflow and permissions. Source inspection identifies the simulated-role boundary and missing read policy. Guided prototype evaluation by Eren on 31 December confirms observed behavior in T, but is not direct stakeholder elicitation. External prototype feedback and structured interview were reported by Eren on 1 January (source CR-03); independent human review remains pending: use [REQUIREMENTS-VALIDATION.md](REQUIREMENTS-VALIDATION.md) to record questions, findings and decisions. Do not invent evidence.

Classification uses independent dimensions: U = user level, S = system level; F = functional, NF = non-functional. Domain-derived rules are marked with G/P/I sources. Rows retain version 0.2 except changed rows marked v0.3 or original requirement IDs retained from P. M = Must, S = Should (proposed priorities). Status: V = implemented with relevant test evidence, P = proposed/unvalidated, L = implemented prototype with policy limitation. V does not mean approved by the client. Dependencies are requirement IDs. Each row states its rationale and verification approach.

## 4. User requirements

| ID / classification / version | Statement | Source; rationale | Priority; dependencies | Status; verification |
| --- | --- | --- | --- | --- |
| UR-01 U/F v0.3 | A requester shall submit a categorized support ticket with title, description and Normal/Urgent priority. | P REQ-01, I2; capture actionable requests | M; SR-01–03 | V; AT-01, creation/form tests |
| UR-02 U/F v0.2 | Users shall retrieve and view recorded tickets with their current status. | P, I2/I3; track progress | M; SR-04–05 | L; persistence/list tests; requester-specific visibility unresolved |
| UR-03 U/F v0.2 | Users shall filter tickets by category and status. | I3; find relevant work | M; SR-05–06 | V; list tests, AT-02 |
| UR-04 U/F v0.2 | Authorized staff shall assign tickets to a technician. | P REQ-02, I4; allocate work | M; SR-08–09 | L; AT-03, workflow tests |
| UR-05 U/F v0.2 | Authorized staff shall advance tickets through a valid lifecycle; unauthorized requesters shall not close them. | P REQ-02/03, I4, G; preserve workflow integrity | M; SR-08, SR-10–12 | L; AT-03/04, workflow tests |
| UR-06 U/F v0.2 | The IT manager shall view ticket totals by status. | P, I3; monitor workload | M; SR-07 | L; AT-02/03, dashboard tests; manager-only access unresolved |

## 5. System requirements and traceability

Original REQ-01 maps to SR-01–04; REQ-02 maps to SR-08–12; REQ-03 maps to SR-08 and SR-10–12. Additional list/dashboard scope maps to SR-05–07. All SR rows are S/F, priority Must, v0.2 except SR-01–05 revised to v0.3 for CR-03.

| ID | The system shall... | Source; rationale | Dependencies | Status; verification |
| --- | --- | --- | --- | --- |
| SR-01 | accept title, description, category and Normal/Urgent priority through a browser form and POST /tickets; omitted priority defaults Normal. | P REQ-01, I2; capture input | UR-01 | V; TicketFormTests, TicketCreationTests, AT-01 |
| SR-02 | reject blank or whitespace title/description and categories outside Network, Hardware, Software, Account, and priority values other than Normal/Urgent; create no ticket on validation failure. | I2, C; data quality | SR-01 | V for rejection; TicketValidationTests; no-record assertion should be checked explicitly |
| SR-03 | trim valid title/description, generate a GUID and UTC creation timestamp, initialize Open and persist the ticket including priority; return HTTP 201 for API creation or redirect to form confirmation. | I2, C; traceable creation | SR-01–02 | V; creation/form/persistence tests, AT-01 |
| SR-04 | persist records in SQLite and return a saved ticket including priority by GUID (200) or 404 for an unknown GUID; existing records default Normal on migration. | I2; continuity across restarts | SR-03 | V; TicketPersistenceTests, AT-01 |
| SR-05 | list ID, title, category, status, priority and UTC creation date; Urgent first with text and color, then newest first and deterministic ID tie-break within priority. | I3, CR-03; urgent workload visibility | SR-03–04 | V on PR #16 candidate; TicketPriorityTests, TicketListDashboardTests; [developer browser display verified](../evidence/tests/priority-browser-2027-01-01.md); stakeholder follow-up pending |
| SR-06 | apply exact category and status filters jointly; blank means all; display an empty state if nothing matches, including unknown filter values. | I3, C; predictable search | SR-05 | V; TicketListDashboardTests, AT-02 (category only manually) |
| SR-07 | show counts for all four statuses, including zero, using the same store, with links to status-filtered lists. | I3; consistent summary | SR-04–06 | V for counts/links; list/dashboard tests, AT-02/03 |
| SR-08 | authorize staff writes only for server-configured Technician or Manager demo roles in Development, ignoring client-supplied role fields; for well-formed workflow requests that reach the handler, reject all other role contexts with HTTP 403. | P REQ-02/03, I4, C; enforce demo policy | UR-04–05 | L; TicketWorkflowTests, AT-04; no real identity |
| SR-09 | assign or reassign an existing Open ticket only to tech-01 or tech-02; reject invalid IDs with 400 and non-Open assignments with 409. | I4, C; allocate valid work | SR-04, SR-08 | L; workflow/storage tests, AT-03; reassignment policy pending |
| SR-10 | advance assigned tickets only Open → In Progress → Resolved → Closed; reject skipped, repeated, reverse, unknown or unassigned transitions with 409. | P, I4, G; protect lifecycle | SR-08–09 | L; TicketWorkflowTests, AT-03; both staff roles currently permitted |
| SR-11 | preserve status and assignee after rejected operations; guard writes using the expected prior state so two competing starts cannot both succeed. | I4, G, C; integrity under concurrency | SR-09–10 | V within prototype; AssignmentStorageTests, TicketWorkflowTests, AT-04 |
| SR-12 | return 204 for successful staff writes, 404 for a valid staff command on a missing ticket, and persist assignment/status in the shared repository for later detail/list/dashboard queries. | I4, C; consistent integration | SR-04, SR-07–11 | V; AssignmentStorageTests, TicketWorkflowTests, AT-03 |

Note: UR/SR traceability is bidirectional, not a literal execution dependency cycle. CR-03 design confirmation is recorded in the validation register; candidate code verified in CI, team review pending. Other policy changes remain unapproved. A proposed clarification is recorded for P's wording “only an authorized IT technician” to resolve versus current Technician **or** Manager behavior; actual client decision remains open.

## 6. Measurable non-functional requirements

All NFRs below are system-level (S/NF), v0.2, draft proposals requiring agreement. Thresholds are targets, not measurements.

| ID | The system shall... | Source; rationale | Priority; dependencies | Status; verification conditions |
| --- | --- | --- | --- | --- |
| NFR-01 | respond to at least 95% of 100 sequential GET /Tickets and 100 GET /Dashboard requests within 500 ms each. | D; responsiveness | S; SR-05–07 | P; seed 1,000 synthetic tickets, local Release build on documented student PC, warm up 10 requests per route, single client, record hardware/OS and latency p95 separately |
| NFR-02 | retain 100% of 20 successfully created synthetic tickets and their saved fields after a clean stop/restart using the same SQLite file. | I2, D; persistence reliability | M; SR-03–04, SR-12 | P for threshold; compare all 20 records by ID before/after; existing AT-01 verifies only one record across restart |
| NFR-03 | reject 100% of a defined matrix of 12 well-formed forbidden staff-write requests (missing/Requester/unknown roles × assignment/status × two valid inputs), with 403 and no change to the target records. | I4, D; demo authorization | M; SR-08–11 | P for complete matrix; run in private Development with seeded assigned Resolved and Open tickets, configure each role; existing tests cover selected cases |
| NFR-04 | allow at least 2 of 3 first-time student participants to create a valid ticket and locate it via a category filter within 3 minutes each without coaching. | D; usability | S; SR-01, SR-05–06 | P; same local browser/seed dataset, scripted task and stopwatch, record individual time and completion; [reported 3/3 within 180 s](../evidence/tests/nfr-04-usability-2027-01-01.md), exact setup and independent observation unverified |

Organizational constraints (not product features): short-lived branches, actual peer reviews before merge, successful CI, test-first core rules, no secrets or real student data in the public repository, English deliverables and evidence-based Kanban. Existing CI runs are evidence for build/test, not the proposed NFR thresholds.

## 7. Interfaces and architecture

Browser: /, /CreateTicket, /Tickets?category=&status=, /Dashboard. HTTP JSON: POST /tickets, GET /tickets/{id}, PUT /tickets/{id}/assignment, PUT /tickets/{id}/status, GET /health. Assignment/status operations are API-only. JSON writes accept value for workflow changes, not a trusted role from the client. SQLite stores Id, Title, Description, Category, Status, CreatedAtUtc, RequesterId (nullable), AssigneeId (nullable), Priority (Normal/Urgent; default Normal); existing records gain nullable assignee and defaulted priority columns. Configuration: HelpDesk:DatabasePath and development-only HelpDesk:DemoRole. No external interface.

Architecture decisions: (1) Razor Pages and minimal APIs share TicketRepository, avoiding duplicate state; trade-off: UI/API creation validation is duplicated and must stay consistent. (2) SQLite with parameterized guarded updates supports a small local deployment and atomic transition checks; trade-off: not designed for distributed/high-write deployment. (3) TicketWorkflow isolates role and lifecycle rules, while server configuration supplies simulated roles; trade-off: no per-user authentication, so deployment is restricted to local synthetic data. See [UML-MODELS.md](UML-MODELS.md).

## 8. Form-based specifications

### FS-01 — Create support ticket (SR-01–04)
Function: create a new support request. Inputs: title (nonblank), description (nonblank), category (one of the four exact strings), priority (Normal/Urgent, omitted defaults Normal). Source: requester browser/API. Preconditions: local application and writable database. Processing: validate; trim text; create GUID and UTC timestamp; initialize Open; persist once including priority. Output/destination: API 201 + ticket/location or browser redirect to confirmation with ID/status. Failure: API 400 or form validation errors, no record added; database failure is not a successful submission (special recovery behavior not specified). Side effects: one row inserted; dashboard Open count increases by one. HTML length limits are not an agreed server-side rule. No authenticated requester ID is claimed. Verification: AT-01, creation/validation/form/persistence tests.

### FS-02 — Assign or change status (SR-08–12)
Function: staff workflow operation. Inputs: existing ticket GUID, assignment/status action, value, trusted server demo role. Preconditions: Development demo context, allowed role, valid assignee or target, appropriate current state. Processing: after successful HTTP routing and request binding, authorize first, validate value, attempt guarded SQL update; only expected state and non-null assignee allow transition. Output for requests reaching the handler: 204 on success; 403 unauthorized, 400 invalid assignee, 404 valid staff command on missing ID, 409 conflicting state/invalid target. Malformed requests may be rejected by framework routing or binding before the workflow handler runs; a 403 is not guaranteed in that case. Side effects: assignment or status only changes on success; counts update when status changes. Concurrency: competing identical starts yield one success and one conflict. Verification: workflow/storage tests, AT-03/04. Real identity/ownership and approval policy pending.

### Decision table — workflow writes

| Role / condition | Operation | Required state | Result / effect |
| --- | --- | --- | --- |
| Missing / Requester / unknown; or non-Development | Any | Any | 403, no change |
| Staff, invalid technician value | Assign | Any | 400, no change |
| Staff, valid command, absent ticket | Assign / move | Absent | 404, no change |
| Staff, tech-01 or tech-02 | Assign | Open | 204, assign/replace, remain Open |
| Staff, valid assignee | Assign | Not Open | 409, no change |
| Staff | Start | Assigned Open | 204, In Progress |
| Staff | Resolve | Assigned In Progress | 204, Resolved |
| Staff | Close | Assigned Resolved | 204, Closed |
| Staff | Move | Unassigned, wrong prior state, unknown or reverse target | 409, no change |

The decision table applies to well-formed requests reaching the workflow handler. Within the handler, authorization precedes business-value validation; framework routing and binding can reject malformed requests earlier. An invalid status target is rejected before checking ticket existence. Staff = Technician or Manager in the current simulation; this is not a validated real-world policy.

## 9. Scenarios and acceptance

**SC-01 / UR-01–02, SR-01–04 (AT-01):** Given a private application with a writable empty test database, a requester submits a Network Wi-Fi problem with nonblank text. Confirm the unique ID and Open status; restart and retrieve by ID. Alternative: blank title/description or unsupported category must produce validation failure without adding a row. Concurrent valid submissions receive distinct GUIDs; simultaneous creation was not manually demonstrated. End state: valid ticket persisted, invalid input rejected. Actual evidence: successful form confirmation and later retrieval after restart; negative paths covered by automated tests; explicit no-row assertion should be confirmed.

**SC-02 / UR-02/03/06, SR-05–07 (AT-02):** Given two Open tickets in Network and Hardware, list shows both newest first within the same priority; an older matching Urgent ticket precedes a newer Normal ticket and displays a highlighted Urgent label. Network filter shows only Wi-Fi. Combining status/category must narrow the result; no match shows an empty state. Dashboard reports Open 2, others 0. Concurrent status changes may change counts between requests; no transactional snapshot across different HTTP requests is promised. End state: records unchanged by reads. Actual evidence: manual list, category filter and initial counts; combined/no-match covered by tests; revised priority sorting and persistence verified by TicketPriorityTests in PR #16; developer browser display verified in [CR-03 evidence](../evidence/tests/priority-browser-2027-01-01.md); stakeholder follow-up pending.

**SC-03 / UR-04–05, SR-08–12 (AT-03/04):** Given Open Wi-Fi ticket, staff assigns tech-01, starts and resolves it. Restart with Requester demo role: closing returns 403 and retains Resolved/tech-01. Restart as Technician and close; dashboard shows Open 1 and Closed 1 (second ticket remains Open). Alternative: unassigned start, skip, reversal and closed reassignment rejected; competing starts allow one write only. End state: Closed and persisted; rejected operations leave original state unchanged. Actual evidence: manual PowerShell and dashboard sequence, automated concurrency/invalid tests. Per-transition filtered list not manually inspected.

## 10. Validation, assumptions and change history

See [REQUIREMENTS-VALIDATION.md](REQUIREMENTS-VALIDATION.md) for outstanding decisions, validation checklist and change record. The original proposal is the initial scope; the present draft must not be backdated. Review against validity, consistency, completeness, realism, verifiability, comprehensibility and traceability before declaring a validated baseline.

Version history: proposal v0.1 (initial three requirements; exact approval/date not established here); v0.2 (31 December, consolidated requirements, evidence mapping and proposed NFRs). This documentation revision is not itself one of the two required meaningful product requirement changes. v0.3 (1 January): CR-03 revised rule, reported design confirmation and automated verification at [refactor CI](https://github.com/erentercan/university-it-helpdesk/actions/runs/53143388419). CR-01/02 recorded but not implemented; full SRS approval pending. Prepared with ChatGPT assistance under Eren's direction; actual decisions and contribution evidence must be recorded separately.
