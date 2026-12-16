# Log search

`logs_search` searches the server's log. It can only be used with the master key.

## Fields
| Field | Meaning | Rules |
|---|---|---|
| `level` | Exact Serilog level: `Information`, `Warning`, `Error` or `Fatal`. | Optional. |
| `text` | Text in the log message (case-insensitive for a-z). | Optional. `%` and `_` are ordinary characters. |
| `fromUtc` | Only entries at or after this time. | Optional, UTC. |
| `toUtc` | Only entries before this time. | Optional, UTC. |
| `page` | Page number. | At least 1, default 1. |
| `pageSize` | Entries per page. | 1-500, default 50. |

The response has `items` (newest first, each with `id`, `timestampUtc`, `level`, `message`, `exception` and `properties`), `totalCount`, `page` and `pageSize`.

## Rules
- Times are UTC. Convert the user's local time (Denmark: UTC+1, summer UTC+2) before searching.
- Only `Information` and higher are logged, and the log is kept under 1 GiB by deleting the oldest entries.

## Workflows
### Find errors around a time
1. `logs_search` with `level: "Error"`, `fromUtc` a little before and `toUtc` a little after the time.
2. If there are none, search again without `level` to see warnings and what happened.
3. Read `exception` for the stack trace, and summarise for the user.

### Check the nightly recipe sync
1. `logs_search` with `text: "sync"` and `fromUtc` the night before.

## Example
`logs_search` with `{ "request": { "level": "Error", "fromUtc": "2026-12-16T00:00:00Z" } }` → `{ "items": [ … ], "totalCount": 2, "page": 1, "pageSize": 50 }`
