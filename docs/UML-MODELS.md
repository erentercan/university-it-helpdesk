# UML models — integrated MVP

Version 0.3, 1 January 2027 (CR-03 candidate). Draft models the implementation in [PR #16](https://github.com/erentercan/university-it-helpdesk/pull/16) at `764820a` and [SRS](SRS.md). These are models of the observed implementation and intended actor goals, not a claim of production access enforcement. All five source diagrams have been rendered locally with PlantUML 1.2025.10; the rendered SVGs and source files are linked below. Model scope still needs team/client validation.

## 1. Use case diagram — system boundary (UR-01–06)

The associations show intended actor goals. Read access is currently unrestricted in the synthetic prototype; staff writes use configured demo roles. This is not an enforced authorization matrix.

![use-case model](uml/use-case.svg)

[PlantUML source](uml/use-case.puml)

CR-03 adds Normal/Urgent priority at ticket creation and urgent-first list ordering; within each priority, ordering is newest first with ID tie-break. Existing category/status filters remain unchanged. University administration is an affected stakeholder, not an actor of a demonstrated direct interface. See SR-08 for staff-write authorization and the validation register for unresolved read policy.

## 2. Class diagram — core domain (SR-01–12)

![class model](uml/class.svg)

[PlantUML source](uml/class.puml)

The dependency multiplicities describe one shared repository per service and zero or more stored tickets, not in-memory composition. SQLite is represented as a database-stereotyped class for class-diagram syntax. Status/category/priority are strings in the code. Ticket, TicketFormInput and CreateTicketRequest default priority to Normal; API and form both call TicketPriority.IsValid. SQLite adds the defaulted Priority column to existing records; the shared repository persists priority and orders urgent tickets first. Do not model a fictitious User or Technician database table.

## 3. Sequence diagram — successful browser creation (SR-01–04, AT-01)

![creation-sequence model](uml/creation-sequence.svg)

[PlantUML source](uml/creation-sequence.puml)

The form validates priority using TicketPriority.IsValid before creating a ticket. Valid submissions persist priority and show it on the confirmation; the alternate invalid form path does not insert a row. The API equivalent uses the same priority validation and returns 201 with a Location for valid input or 400 for invalid input.

## 4. Sequence diagram — denied close (SR-08/10–11, AT-04)

![denied-close-sequence model](uml/denied-close-sequence.svg)

[PlantUML source](uml/denied-close-sequence.puml)

The read in this demonstration is possible because requester-specific read authorization is not implemented. The server role is not accepted from a client JSON field. The 403 applies to well-formed requests reaching the handler; routing and binding may reject malformed requests earlier. This failure path is confirmed by AT-04.

## 5. State diagram — ticket lifecycle (SR-03, SR-09–12)

![state model](uml/state.svg)

[PlantUML source](uml/state.puml)

Closed is a persisted terminal status, not record deletion. The current staff guard permits Technician and Manager; ownership, resolution notes, reopening and deadline policy are pending.

## 6. Evolution and traceability

- The proposal described the four-state lifecycle and initial three requirements; the implemented creation/persistence work (#5) established the Ticket and shared repository.
- The list/dashboard increment (#6) added reads and grouped counts through that repository; no parallel storage model.
- The workflow increment (#7) added nullable AssigneeId, TicketWorkflow and guarded writes. Its integration with #6 retained one shared row mapper. This explains the current model and the concurrency/failure guard.
- CR-03 (PR #16) adds priority to the creation/list workflow and shared storage. The use case, class and successful-creation sequence models and matching SVGs were revised. Denied-close and lifecycle sources remain unchanged because CR-02 reopening is pending.
- These are newly consolidated diagrams of that observed history, not fabricated earlier diagram versions. If the client approves a rule change, update the state/sequence models and link the decision, tests and implementation revision.

Prepared with ChatGPT assistance. Rendering verified for all five diagrams in the #10 technical audit and CR-03 revision. Team and stakeholder review remain pending.
