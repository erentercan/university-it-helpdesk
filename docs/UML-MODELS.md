# UML models — integrated MVP

Version 0.2, 31 December 2026. Draft aligned with main `b338870` and [SRS](SRS.md). These are models of the observed implementation and intended actor goals, not a claim of production access enforcement. All five source diagrams are provided in PlantUML notation; render and inspect them with a local PlantUML installation before final report export. The class notation and denied-close sequence were corrected following the PR #8 review; rendering the revised models remains part of #10.

## 1. Use case diagram — system boundary (UR-01–06)

The associations show intended actor goals. Read access is currently unrestricted in the synthetic prototype; staff writes use configured demo roles. This is not an enforced authorization matrix.

```plantuml
@startuml
left to right direction
actor Requester
actor "IT Technician" as Tech
actor "IT Manager" as Manager
rectangle "University IT Help Desk System" {
  usecase "Submit categorized ticket" as UC1
  usecase "View saved ticket" as UC2
  usecase "List / filter tickets" as UC3
  usecase "Assign technician" as UC4
  usecase "Advance ticket status" as UC5
  usecase "View workload dashboard" as UC6
}
Requester -- UC1
Requester -- UC2
Requester -- UC3
Tech -- UC2
Tech -- UC3
Tech -- UC4
Tech -- UC5
Manager -- UC3
Manager -- UC4
Manager -- UC5
Manager -- UC6
note bottom of UC5
  Staff operations are API-only.
  Current server demo role is process-wide.
end note
note bottom of UC2
  Requester visibility is not enforced.
  Client policy decision pending.
end note
@enduml
```

University administration is an affected stakeholder, not an actor of a demonstrated direct interface. See SR-08 for staff-write authorization and the validation register for unresolved read policy.

## 2. Class diagram — core domain (SR-01–12)

```plantuml
@startuml
hide empty members
class Ticket {
  +Id : Guid
  +Title : string
  +Description : string
  +Category : string
  +Status : string
  +CreatedAtUtc : DateTimeOffset
  +RequesterId : string [0..1]
  +AssigneeId : string [0..1]
}
class TicketRepository {
  +Add(ticket)
  +FindById(id) : Ticket [0..1]
  +List(category, status) : Ticket [0..*]
  +GetStatusCounts()
  ~TryAssign(id, assignee) : WriteResult
  ~TryMove(id, previous, target) : WriteResult
}
class TicketWorkflow {
  +Assign(id, role, assignee) : HttpStatusCode
  +Move(id, role, target) : HttpStatusCode
}
class CreateTicketModel
class TicketsModel
class DashboardModel
class CreateTicketRequest {
  +Title : string
  +Description : string
  +Category : string
}
class WorkflowChange {
  +Value : string [0..1]
}
class "Minimal API endpoints" as Api <<boundary>>
class "SQLite / Tickets" as DB <<database>>
CreateTicketModel --> "1" TicketRepository
TicketsModel --> "1" TicketRepository
DashboardModel --> "1" TicketRepository
TicketWorkflow --> "1" TicketRepository
TicketRepository ..> "0..*" Ticket : reads / writes
TicketRepository --> DB : parameterized SQL
Api ..> TicketRepository : create / read
Api ..> TicketWorkflow : staff writes
Api ..> CreateTicketRequest
Api ..> WorkflowChange
note right of Ticket
  Requester and assignee are nullable references,
  not implemented authenticated user entities.
end note
@enduml
```

The dependency multiplicities describe one shared repository per service and zero or more stored tickets, not in-memory composition. Status/category are strings in the code. Do not model a fictitious User or Technician database table.

## 3. Sequence diagram — successful browser creation (SR-01–04, AT-01)

```plantuml
@startuml
actor Requester
participant Browser
participant CreateTicketModel as Page
participant TicketRepository as Repo
database SQLite
Requester -> Browser : Enter title, description, category
Browser -> Page : POST /CreateTicket (form + antiforgery)
activate Page
Page -> Page : Validate and trim input
alt valid input
  Page -> Page : Create GUID, UTC timestamp, Open ticket
  Page -> Repo : Add(ticket)
  Repo -> SQLite : INSERT with parameters
  SQLite --> Repo : Insert succeeds
  Repo --> Page : Return
  Page --> Browser : 302 redirect with createdId
  deactivate Page
  Browser -> Page : GET /CreateTicket?createdId=...
  Page -> Repo : FindById(id)
  Repo -> SQLite : SELECT by ID
  SQLite --> Repo : Stored row
  Repo --> Page : Ticket
  Page --> Browser : 200 confirmation with ID/status
  Browser --> Requester : Success message
else invalid input
  Page --> Browser : Redisplay validation errors
  Browser --> Requester : Correct form input
end
@enduml
```

The alternate invalid form path does not insert a row. The API equivalent returns 201 and a Location for valid input or 400 for invalid input.

## 4. Sequence diagram — denied close (SR-08/10–11, AT-04)

```plantuml
@startuml
actor "Requester (demo)" as Requester
participant "PUT /tickets/{id}/status" as StatusApi
participant "GET /tickets/{id}" as DetailApi
participant TicketWorkflow as Workflow
participant TicketRepository as Repo
database SQLite
note over StatusApi : Development server configured as Requester
Requester -> StatusApi : PUT value = Closed (well-formed request)
StatusApi -> Workflow : Move(id, serverRole, Closed)
Workflow -> Workflow : IsStaff(Requester) = false
Workflow --> StatusApi : Forbidden
StatusApi --> Requester : HTTP 403
note over Workflow,SQLite
  No write is issued.
  Previously Resolved ticket remains unchanged.
end note
Requester -> DetailApi : GET /tickets/{id}
DetailApi -> Repo : FindById(id)
Repo -> SQLite : SELECT by ID
SQLite --> Repo : Resolved row, assignee tech-01
Repo --> DetailApi : Ticket
DetailApi --> Requester : HTTP 200, unchanged ticket
@enduml
```

The read in this demonstration is possible because requester-specific read authorization is not implemented. The server role is not accepted from a client JSON field. This failure path is confirmed by AT-04.

## 5. State diagram — ticket lifecycle (SR-03, SR-09–12)

```plantuml
@startuml
[*] --> Open : Valid creation
Open --> Open : Assign / reassign [staff, valid assignee]
Open --> InProgress : Start [staff, assigned]
InProgress --> Resolved : Resolve [staff, assigned]
Resolved --> Closed : Close [staff, assigned]
state "In Progress" as InProgress
note right of Open
  No unassigned start.
end note
note right of Closed
  No reopen or reassignment
  in the current baseline.
end note
note bottom of Resolved
  Unauthorized well-formed writes reaching the handler: 403.
  Invalid state changes: 409.
  Rejected operations leave state unchanged.
end note
@enduml
```

Closed is a persisted terminal status, not record deletion. The current staff guard permits Technician and Manager; ownership, resolution notes, reopening and deadline policy are pending.

## 6. Evolution and traceability

- The proposal described the four-state lifecycle and initial three requirements; the implemented creation/persistence work (#5) established the Ticket and shared repository.
- The list/dashboard increment (#6) added reads and grouped counts through that repository; no parallel storage model.
- The workflow increment (#7) added nullable AssigneeId, TicketWorkflow and guarded writes. Its integration with #6 retained one shared row mapper. This explains the current model and the concurrency/failure guard.
- These are newly consolidated diagrams of that observed history, not fabricated earlier diagram versions. If the client approves a rule change, update the state/sequence models and link the decision, tests and implementation revision.

Prepared with ChatGPT assistance. Team review and rendered-diagram verification remain pending.
