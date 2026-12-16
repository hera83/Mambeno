# Server status

`health_get` returns the server status and how fresh the recipe data is.

## Fields
| Field | Meaning |
|---|---|
| `status` | `Healthy`, or `Unhealthy` if the recipe data has never been synced or the last successful sync is older than the limit (`RecipeSync:MaxDataAgeDays`, 7 days by default). |
| `timestampUtc` | The server's current time (UTC). |
| `dataLastUpdatedUtc` | When the recipe data was last successfully synced from mambeno.dk (UTC), or null if it never has been. |
| `message` | Why the status is `Unhealthy`; null when healthy. |

## Rules
- In MCP an `Unhealthy` status is returned as data, not as an error. The REST API answers 503 in the same situation.
- The data can still be searched when the status is `Unhealthy`. Tell the user that the recipes may be out of date.

## Workflows
### Check that the data is up to date
1. `health_get`: read `status` and `dataLastUpdatedUtc`.
2. If `status` is `Unhealthy`, tell the user the `message`. With the master key, `logs_search` with `text: "sync"` shows what went wrong.

## Example
`health_get` → `{ "status": "Healthy", "timestampUtc": "2026-12-16T10:00:00Z", "dataLastUpdatedUtc": "2026-12-16T02:31:12Z", "message": null }`
