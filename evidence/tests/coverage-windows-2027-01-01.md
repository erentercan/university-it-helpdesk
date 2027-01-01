# Windows coverage measurement — 2027-01-01

Tester: Eren Tercan, with technical assistance. Source baseline b10724ab6c4b65e41cb8e3628e03d88f322dee9b (the immediately following Git status/HEAD output confirmed this clean checkout). Actual supplied terminal output and Cobertura XML were inspected. No additional test run was performed by the document author.

```powershell
$results = Join-Path $env:TEMP ("helpdesk-coverage-" + [guid]::NewGuid())
dotnet test tests/HelpDesk.Tests/HelpDesk.Tests.csproj --configuration Release --collect "Code Coverage;Format=Cobertura" --results-directory "$results"
```

Actual result: 24 total, 24 passed, 0 failed, 0 skipped; test duration 3.1 s; successful build/test overall 7.4 s. xUnit VSTest adapter 3.1.5, .NET 10.0.16. Cobertura attachment produced. Repeated missing-wwwroot warnings are non-blocking for these tests; negative HTTP responses were expected test cases. The original XML has workstation/user-specific absolute paths and is retained by Eren, not uploaded to the public repository. Original XML SHA-256: `29d84b180875c9639f6ad77b2412f3ecac44edbd21ee1fd0e521dcfc74fc2389`. XML timestamp: 1798807356 (2027-01-01 12:42:36 UTC).

## Predeclared core business scope

Parsed HelpDesk.Web package class-level lines, normalize filenames relative to src/HelpDesk.Web, count unique executable line numbers per source file, mark covered if any class entry has hits > 0. Branch pairs from condition-coverage counts per unique file/line; no conflicting repeated branch counts were observed. Retain the seven source files specified before the test. Exclude tests, generated Razor views, external assemblies and DTO-only Models/Ticket.cs. Include all instrumented lines in the seven selected files (including form-input and workflow-change record lines located in those files).

| File | Covered / valid lines | Line % | Covered / valid branches | Uncovered executable lines |
| --- | ---: | ---: | ---: | --- |
| Program.cs | 62 / 64 | 96.88% | 19 / 20 | 18, 19 |
| Data/TicketWorkflow.cs | 22 / 22 | 100% | 26 / 26 | None |
| Data/TicketRepository.cs | 105 / 105 | 100% | 20 / 20 | None |
| Data/TicketRepository.Workflow.cs | 14 / 14 | 100% | 6 / 6 | None |
| Pages/CreateTicket.cshtml.cs | 28 / 32 | 87.50% | 6 / 10 | 37, 42, 47, 52 |
| Pages/Tickets.cshtml.cs | 12 / 12 | 100% | 4 / 4 | None |
| Pages/Dashboard.cshtml.cs | 8 / 8 | 100% | 0 / 0 | None |
| **Total** | **251 / 257** | **97.67%** | **81 / 86 (94.19%)** | **6** |

All seven files were present. Target 80% core executable-line coverage met. Branch coverage is a separate supporting metric.

Raw XML collector totals (different denominator; do not substitute for scoped source lines): all instrumented assemblies 658/681 (96.62%) lines, 110/116 (94.83%) branches; HelpDesk.Web package reported 92.93% line coverage and 94.79% branch coverage. The raw aggregate includes compiler-generated methods and other source scope; test assembly coverage is not evidence of product coverage. The custom calculation uses unique source lines rather than raw method counts.

## Gaps and interpretation

Program.cs 18–19: default SQLite path fallback not exercised; tests deliberately configure isolated paths. Do not weaken isolation just to increase coverage. CreateTicket.cshtml.cs 37, 42, 47, 52: form-side invalid title, description, category and invalid ModelState return. Existing JSON API invalid input tests do not exercise these form paths. Add actual form rejection/no-insert tests in subsequent work. 100% measured workflow line/branch coverage does not prove all input combinations, security or requirements correctness. Controlled fault detection is documented separately and completed; CR-03 candidate regression is also verified. This measurement predates both subsequent code changes.

This is an auditable derived summary of supplied XML, not a full raw coverage archive. Reproduce the calculation from original XML or rerun the documented command.
