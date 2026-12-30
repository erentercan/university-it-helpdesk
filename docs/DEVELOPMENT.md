# Development and collaboration

## Requirements

- .NET SDK 10
- Git

## Run the web application

```bash
dotnet restore src/HelpDesk.Web/HelpDesk.Web.csproj
dotnet run --project src/HelpDesk.Web/HelpDesk.Web.csproj
```

Open the local URL shown in the terminal. Visit `/health` for the smoke check.

## Run automated tests

```bash
dotnet test tests/HelpDesk.Tests/HelpDesk.Tests.csproj
```

## SQLite storage and ticket UI (REQ-01)

The app uses `Microsoft.Data.Sqlite`. By default it creates
`src/HelpDesk.Web/data/helpdesk.db` at first ticket request.
The directory's `.gitignore` prevents local database files from being committed.

For a different location, set `HelpDesk__DatabasePath` to an absolute
filename in the application environment. Every integration test uses its own uniquely named temporary directory and
SQLite file through the `TemporaryTicketDatabase` helper, which overrides
`HelpDesk:DatabasePath`. Hosts and clients are disposed before the directory
is deleted. The persistence test intentionally shares one temporary file
across two hosts; the isolation regression test uses two separate files.
Tests do not use or delete the developer's normal database.

- `POST /tickets`: create a ticket. JSON fields are `title`, `description`, and `category`. The initial status is `Open`.
- `GET /tickets/{guid}`: retrieve a saved ticket by ID; unknown IDs return 404.
- Missing/blank titles or descriptions and unknown categories return HTTP 400.
- Allowed categories: Network, Hardware, Software, Account.
- `GET /CreateTicket`: display the HTML form. `POST /CreateTicket`: save the ticket and redirect to a confirmation with the ID.

The database contains **synthetic test tickets only**. Do not enter real
personal data. Requester identities and role authorization are not yet implemented and remain out of scope for this feature.

## Team workflow (Kanban)

- Board columns: Backlog, Ready, In Progress, Review, Done.
- Initial WIP limits: In Progress <= 2; Review <= 1.
- Work on short-lived branches associated with a GitHub issue.
- Open a pull request and ask another student to review it.
- Merge only after review and passing CI.
- Each student contributes to requirements, implementation, tests and reviews.
- For business rules, preserve separate Red, Green and Refactor revisions.
- Do not treat the scaffold smoke test as a TDD cycle.
- Do not store passwords, API keys or real student data in this public repository.

## Status

Ticket creation, validation, SQLite persistence and the Razor Pages form
passed nine automated tests in the developer's Windows environment before
the test-isolation review fix. The updated suite adds an isolation and
cleanup regression test (ten tests expected). The revised suite requires
fresh local/CI verification and peer approval before merging.

The remaining MVP features, role authorization, deployment and recovery
evidence are not implemented yet.
