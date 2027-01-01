# CR-03 browser verification — 2027-01-01

Operator: Eren Tercan. Source: screenshot supplied in project chat after instructions to create an Urgent ticket followed by a Normal ticket in a temporary local database. The screenshot shows `http://127.0.0.1:18081/Tickets` with all categories/statuses, two matching records, both Open, both displayed as 2027-01-01 13:18 UTC.

| Display order | Title | Category | Priority | Visual observation |
| --- | --- | --- | --- | --- |
| 1 | Wi-Fi connection problem | Network | Urgent | Bold dark-red label on pale-red background |
| 2 | Printer Problem | Hardware | Normal | Plain text |

The page explains urgent-first ordering and newest-first within each priority. Observed UI matches the requested order and text/color emphasis. The screenshot only displays minute precision; it does not independently establish exact creation order, same-priority ordering, filtered order, migration or persistence. The automated test `OlderUrgentTicketAppearsBeforeNewerNormalTicket` deliberately constructs a later Normal timestamp and verifies filtered sorting and persisted priority. [Refactor CI](https://github.com/erentercan/university-it-helpdesk/actions/runs/53143388419) passed 27/27; Eren also reported 27/27 locally. This is developer browser verification, not follow-up approval by Tarık. Raw screenshot retained in project chat; unrelated browser tabs and desktop details are not published. Peer review, UML updates and current-head CI remain necessary before merge.
