# UML models — integrated MVP

Version 0.2, 31 December 2026 (rendered technical revision). Draft aligned with main `b338870` and [SRS](SRS.md). These are models of the observed implementation and intended actor goals, not a claim of production access enforcement. All five source diagrams have been rendered locally with PlantUML 1.2025.10; the rendered SVGs and source files are linked below. Model scope still needs team/client validation.

## 1. Use case diagram — system boundary (UR-01–06)

The associations show intended actor goals. Read access is currently unrestricted in the synthetic prototype; staff writes use configured demo roles. This is not an enforced authorization matrix.

![use-case model](uml/use-case.svg)

[PlantUML source](uml/use-case.puml)

University administration is an affected stakeholder, not an actor of a demonstrated direct interface. See SR-08 for staff-write authorization and the validation register for unresolved read policy.

## 2. Class diagram — core domain (SR-01–12)

![class model](uml/class.svg)

[PlantUML source](uml/class.puml)

The dependency multiplicities describe one shared repository per service and zero or more stored tickets, not in-memory composition. SQLite is represented as a database-stereotyped class for class-diagram syntax. Status/category are strings in the code. Do not model a fictitious User or Technician database table.

## 3. Sequence diagram — successful browser creation (SR-01–04, AT-01)

![creation-sequence model](uml/creation-sequence.svg)

[PlantUML source](uml/creation-sequence.puml)

The alternate invalid form path does not insert a row. The API equivalent returns 201 and a Location for valid input or 400 for invalid input.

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
- These are newly consolidated diagrams of that observed history, not fabricated earlier diagram versions. If the client approves a rule change, update the state/sequence models and link the decision, tests and implementation revision.

Prepared with ChatGPT assistance. Rendering verified in the #10 technical audit; team and stakeholder review remain pending.
