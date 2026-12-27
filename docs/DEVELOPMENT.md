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

Initial scaffold only. Ticket features, the SQLite database, role authorization, deployment and recovery evidence are not implemented yet.
