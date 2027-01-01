# Independent combined delivery verification — 1 January 2027

Tester: Hasan Hüseyin Demir, with technical assistance under his direction. This is a new independently executed private check while #20/#21 were still open, not a relabeling of prior CI and not an unaided human, stakeholder or instructor review.

## Exact candidate and scope

| Source | Exact revision |
| --- | --- |
| Current main at verification (#16 already merged) | [58d5fbd888f3541153aca4f6d8df00803a323d95](https://github.com/erentercan/university-it-helpdesk/commit/58d5fbd888f3541153aca4f6d8df00803a323d95) |
| PR #21 UTC normalization | [8fb2de33400ac49c7fda483133f9f11738e75b5f](https://github.com/erentercan/university-it-helpdesk/commit/8fb2de33400ac49c7fda483133f9f11738e75b5f) |
| PR #20 NFR and delivery docs | [ad67ab289dd093857016b24e9b68f0b62ea03baa](https://github.com/erentercan/university-it-helpdesk/commit/ad67ab289dd093857016b24e9b68f0b62ea03baa) |
| Temporary local combined verification commit (not pushed) | `ecaf4758dccb70ae09dac47c74828742857ae26e` |
| Git tree actually tested | `16e0acb2cba9478f46820e8fbacb2db70c49f452` |

A fresh local verification branch started from main, normally merged #21 and then #20. Both merges were clean. No production/code edit, live branch change or existing database access. After the runs, `git status --porcelain` returned empty. The temporary merge SHA is local; the three source refs and tree hash make the contents reproducible. This is not a submitted release revision.

Reproduce in a separate scratch clone with .NET SDK 10.0.103:

```bash
git switch --detach 58d5fbd888f3541153aca4f6d8df00803a323d95
git switch -c local-verification
git merge --no-ff 8fb2de33400ac49c7fda483133f9f11738e75b5f
git merge --no-ff ad67ab289dd093857016b24e9b68f0b62ea03baa
git rev-parse HEAD^{tree}
dotnet test tests/HelpDesk.Tests/HelpDesk.Tests.csproj --configuration Release --verbosity minimal
python3 -u ops/measure_nfr.py
git status --porcelain
```

## Actual full Release regression

Exit code 0; 33 passed, zero failed/skipped. Paths in the console output below were replaced only to avoid publishing machine-specific scratch paths.

```text
  Determining projects to restore...
  Restored [repo]/src/HelpDesk.Web/HelpDesk.Web.csproj (in 38.82 sec).
  Restored [repo]/tests/HelpDesk.Tests/HelpDesk.Tests.csproj (in 53.7 sec).
  HelpDesk.Web -> [repo]/src/HelpDesk.Web/bin/Release/net10.0/HelpDesk.Web.dll
  HelpDesk.Tests -> [repo]/tests/HelpDesk.Tests/bin/Release/net10.0/HelpDesk.Tests.dll
Test run for [repo]/tests/HelpDesk.Tests/bin/Release/net10.0/HelpDesk.Tests.dll (.NETCoreApp,Version=v10.0)
VSTest version 18.0.1 (x64)

Starting test execution, please wait...
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    33, Skipped:     0, Total:    33, Duration: 6 s - HelpDesk.Tests.dll (net10.0)
```

## Actual technical NFR measurement

The existing #20 script executed on the same combined Release build, using its own private loopback hosts and temporary synthetic SQLite file. It created 1,000 records, compared 20 full records across restart, warmed each route 10 times then measured 100 sequential GETs, and checked 12 forbidden staff writes with unchanged records. Exit code 0.

```text
Environment: Linux-6.18.64-x86_64-with-glibc2.41 logical CPUs: 9
Revision: ecaf4758dccb70ae09dac47c74828742857ae26e
.NET: 10.0.103
{
  "NFR-02": {
    "matched": 20,
    "expected": 20,
    "pass": true
  },
  "NFR-01": {
    "/Tickets": {
      "requests": 100,
      "within_500_ms": 100,
      "p95_ms": 27.302,
      "pass": true
    },
    "/Dashboard": {
      "requests": 100,
      "within_500_ms": 100,
      "p95_ms": 3.133,
      "pass": true
    }
  },
  "NFR-03": {
    "forbidden_unchanged": 12,
    "expected": 12,
    "pass": true
  },
  "NFR-04": {
    "status": "not measured; three first-time human participants required"
  }
}
NFR-01 hosted-runner measurement, not certification of the student-PC threshold.
```

The 100/100 responses within 500 ms on each route are observations on the documented private Linux cloud runner, not certification on the proposed student PC or concurrent load. NFR-02 and NFR-03 passed the defined synthetic checks; NFR-04 requires three genuine first-time human participants and is unmeasured. Requirements thresholds and acceptance remain proposals pending stakeholder validation.

## CI trace and final gate

- #20's exact head ad67ab2 had successful historic [NFR CI 53163373751](https://github.com/erentercan/university-it-helpdesk/actions/runs/53163373751) and [CI 53163373778](https://github.com/erentercan/university-it-helpdesk/actions/runs/53163373778), both on older merge 6b8a920 into b17820b (27/27, rollback; NFR p95 5.127/0.706 ms, 20/20, 12/12). It does not establish the current combined source.
- #21 refreshed [CI 53164717036](https://github.com/erentercan/university-it-helpdesk/actions/runs/53164717036) actually checked out c11bddc (8fb2de3 into 58d5fbd), passed 33/33, Docker recovery/rollback and packaging. Recovery artifact 18412560144; image artifact 18411726946, **candidate** not final main. The first retarget run 53164352917 tested the old stacked base and is superseded.
- Both PRs still required current review and main integration when measured. Subsequently [Berke approved exact #21 head 8fb2de3](https://github.com/erentercan/university-it-helpdesk/pull/21#pullrequestreview-6584683342) prior to [main merge b31ae7e](https://github.com/erentercan/university-it-helpdesk/commit/b31ae7ec0b1ca4db4db047332becf85d167994ed); post-merge CI [53167428977](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167428977) passed 33/33. #20 then received [Berke's current-head assisted review](https://github.com/erentercan/university-it-helpdesk/pull/20#pullrequestreview-6584686416) and merged to [main fc6d992](https://github.com/erentercan/university-it-helpdesk/commit/fc6d9927a13e02c69b04d46a99b486f170b37729), [CI 53167484289](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484289) and [NFR 53167484326](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484326). See exact-main follow-up below. No release tag was created and no claim of submission, whole-SRS approval, production security or human usability is made.

## Additional measured coverage — same combined candidate

After the above NFR measurement finished, collected coverage separately (to avoid affecting measured latency) with the same predeclared seven-file scope as the historical Windows baseline. Actual command, from the same clean candidate:

```bash
dotnet test tests/HelpDesk.Tests/HelpDesk.Tests.csproj --configuration Release --no-build --no-restore --collect 'Code Coverage;Format=Cobertura' --results-directory <temporary-results> --verbosity minimal
```

Actual run: **33/33 passed, 0 failed/skipped**, six seconds test duration. A Cobertura XML attachment was produced (166,434 bytes). The raw XML includes scratch paths, so it is not published; SHA-256 `19af7a064611b86bde06a73db235c011e92919f67a17978988dd4d08189e5c6a`, XML timestamp 1798821554. Count unique executable source line numbers per file in HelpDesk.Web classes; a line is covered if any class entry has positive hits. Branch pairs use the condition-coverage counts per unique file/line; no conflicting repeated branch counts were found. Exclude generated Razor, DTO-only Models/Ticket.cs, external and test assemblies, matching the declared baseline scope.

| File | Covered/valid lines | Line coverage | Covered/valid branches | Uncovered lines |
| --- | ---: | ---: | ---: | --- |
| Program.cs | 68/70 | 97.14% | 21/22 | 18, 19 |
| Data/TicketWorkflow.cs | 22/22 | 100.00% | 26/26 | None |
| Data/TicketRepository.cs | 110/110 | 100.00% | 22/22 | None |
| Data/TicketRepository.Workflow.cs | 18/18 | 100.00% | 6/6 | None |
| Pages/CreateTicket.cshtml.cs | 31/36 | 86.11% | 7/12 | 37, 42, 47, 52, 57 |
| Pages/Tickets.cshtml.cs | 12/12 | 100.00% | 4/4 | None |
| Pages/Dashboard.cshtml.cs | 8/8 | 100.00% | 0/0 | None |
| **Total** | **269/276** | **97.46%** | **86/92 (93.48%)** | **7** |

All seven declared files present, exceeding the proposed 80% core line target. Raw HelpDesk.Web package reports 92.31% line and 94.44% branch coverage (different denominator). The seven uncovered lines are the default-path fallback and invalid-form validation paths; test isolation is intentional and must not be weakened to inflate coverage. This measurement is for the combined local candidate only, not final main or full product-security coverage. The Windows baseline 251/257 (97.67%) remains separately attributable to Eren's original measurement.

## Post-merge follow-up — exact integrated main

Both #21 and #20 were subsequently merged after recorded current-head peer approvals with disclosed assistance. Fetched actual main [main fc6d992](https://github.com/erentercan/university-it-helpdesk/commit/fc6d9927a13e02c69b04d46a99b486f170b37729), [CI 53167484289](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484289) and [NFR 53167484326](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484326). Its Git tree is **16e0acb2cba9478f46820e8fbacb2db70c49f452**, exactly identical to the independently tested local combined revision (full Git diff empty). Thus the previously observed independent test/coverage/NFR results describe the same source contents, while remaining separate actual executions.

- [Main CI run 53167484289](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484289), job 164641725935: actual checkout fc6d9927; 33 passed, 0 failed/skipped. Private Docker candidate health, migration and rollback passed; packaged image and test/recovery artifacts uploaded. Exact [TRX](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484289/artifacts/18412267520), [recovery](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484289/artifacts/18413131240), [versioned image](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484289/artifacts/18413166127); artifact metadata verified for the same main SHA.
- [Main NFR run 53167484326](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484326), job 164641726076: revision fc6d9927 printed by the script; Linux Azure runner (4 logical CPUs), SDK 11.0.101 compiling the net10.0 application. /Tickets 100/100 within 500 ms, p95 10.715 ms; /Dashboard 100/100, p95 1.041 ms; 20/20 full records matched after restart; 12/12 forbidden commands and records unchanged; NFR-04 unmeasured. [Measurement artifact](https://github.com/erentercan/university-it-helpdesk/actions/runs/53167484326/artifacts/18411699690), exact main SHA.
- These are verified integrated application artifacts, not a newly created release tag or instructor submission. After the documentation refresh, check its CI and confirm the instructor-facing source link, access and submission/release choice. Human requirements/acceptance and usability remain open.
