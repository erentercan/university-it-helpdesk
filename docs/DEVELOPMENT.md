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

## SQLite storage (REQ-01; under local verification)

The app uses `Microsoft.Data.Sqlite`. By default it creates
`src/HelpDesk.Web/data/helpdesk.db` at first ticket request.
The directory's `.gitignore` prevents local database files from being committed.

For a different location, set `HelpDesk__DatabasePath` to an absolute
filename in the application environment. Integration tests use an isolated
temporary file via `HelpDesk:DatabasePath`.

- `POST /tickets`: create a ticket. JSON fields are `title`, `description`, and `category`. The initial status is `Open`.
- `GET /tickets/{guid}`: retrieve a saved ticket by ID; unknown IDs return 404.
- Missing/blank titles return HTTP 400.

The database contains **synthetic test tickets only**. Do not enter real
personal data. Requester identities and role authorization are not yet
implemented, and other validation rules are still pending their own tests.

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

Ticket creation, title validation, and SQLite read/write code are present
on the feature branch. SQLite integration tests must still be executed
successfully in the student's environment before this branch is reviewed
and merged. The remaining MVP features, role authorization, deployment and
recovery evidence are not implemented yet.
