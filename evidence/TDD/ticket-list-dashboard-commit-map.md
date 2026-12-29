# Ticket list/dashboard TDD evidence: local-to-published commit map

Issue [#3](https://github.com/erentercan/university-it-helpdesk/issues/3) · [PR #6](https://github.com/erentercan/university-it-helpdesk/pull/6)

The three log files preserve genuine Windows .NET 10 test run output from the original local commits. The initial command-line push could not authenticate on the laptop, so the test-first sequence was published via the authenticated GitHub connector. Commit identifiers changed when the sequence was reproduced on GitHub; absolute checkout paths in the evidence were sanitized for privacy, while the tested source/test files were preserved. The original local short SHAs in the logs are retained, rather than overwritten with misleading published hashes.

| Stage | Original local SHA recorded by run | Corresponding published source/test commit | Published log commit | Recorded local result |
| --- | --- | --- | --- | --- |
| Red | `a47fd06` | [88a74db8d2840ad9ea53315a9884e8e67811ae47](https://github.com/erentercan/university-it-helpdesk/commit/88a74db8d2840ad9ea53315a9884e8e67811ae47) | [e0e9a23](https://github.com/erentercan/university-it-helpdesk/commit/e0e9a23e7da8d47e07a819a7780d152e3c28e192) | 9/9 new cases failed before implementation; exit 1 |
| Green | `14e349a` | [7baf0ad9740b95637a957db550dac829d0bc3a73](https://github.com/erentercan/university-it-helpdesk/commit/7baf0ad9740b95637a957db550dac829d0bc3a73) | [4e9714b](https://github.com/erentercan/university-it-helpdesk/commit/4e9714bd868c226a4b5cb2fbaa3fe5ca05b86f23) | 18 passed, 0 failed; exit 0 |
| Refactor | `5e442e1` | [65d2fbbd154a305c2c421859cd0a63dcb3a59547](https://github.com/erentercan/university-it-helpdesk/commit/65d2fbbd154a305c2c421859cd0a63dcb3a59547) | [339703d](https://github.com/erentercan/university-it-helpdesk/commit/339703d0ebb40eb749af3cc7af76ec8bd1d19c23) | 18 passed, 0 failed; exit 0 |

The published commit history and changed files were checked against the three evidence logs and PR description on 2026-12-29. These are **local results**, not independent verification or GitHub Actions results; this documentation-only mapping does not claim a new test run. Re-run the full suite against the integrated revision after PR #5 merges and #6 is retargeted to main. Peer review, integration testing, and CI remain pending; no real student/staff data or authorization behavior is claimed.
