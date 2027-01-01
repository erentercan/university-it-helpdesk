# Controlled fault detection and restoration — Windows, 2027-01-01

Operator: Eren Tercan. Source: user-supplied PowerShell output; summarized with ChatGPT assistance, local paths omitted. Baseline detached worktree created from clean main at `b10724ab6c4b65e41cb8e3628e03d88f322dee9b`. Synthetic test data and isolated test hosts only; not the running Docker application.

| Stage | Actual observation | Exit |
| --- | --- | --- |
| Original code | `RequesterCannotCloseResolvedTicket`: 1 passed, 0 failed; requester close HTTP 403; 1.5 s test, 4.7 s total | 0 |
| Temporary fault | Diff removes staff guard in `TicketWorkflow.Move` only; PowerShell also introduced a BOM and final blank line. Build succeeds. Requester close HTTP 204; test assertion expected Forbidden, actual NoContent; 1 failed, 0 passed; 1.1 s test, 3.5 s total | 1 (`FAULT_EXIT=1`) |
| Restored regression | `finally` executes `git restore --source=HEAD -- $file`; subsequent full Release run: 24 passed, 0 failed/skipped, 1.7 s test, 3.0 s total. Requester close HTTP 403 again. | 0 (`RESTORED_EXIT=0`) |

Assertion location: `TicketWorkflowTests.cs` lines 38 and 73. The test detects a behavior regression, not a compilation failure. The restored suite was executed in the same temporary worktree. Follow-up PowerShell output confirms `git status --short` empty in the restored detached worktree, HEAD exactly `b10724ab6c4b65e41cb8e3628e03d88f322dee9b`, successful `git worktree remove` without force from the original repository, and empty `git status --short` in the original repository. Cleanup and restoration are verified. Broken source was not committed or pushed in the supplied procedure. Existing missing-wwwroot warnings did not block execution.

Root cause (intentionally injected): omitted staff authorization check. Potential severity: high integrity risk; unauthorized closure. Correction: restore original source, rebuild and run regression. Prevention: preserve authorization checks and require existing denial tests plus CI before merge. This is a controlled experiment, not a real incident or another TDD cycle.
