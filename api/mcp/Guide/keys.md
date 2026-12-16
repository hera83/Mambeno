# API keys

API keys give access to both the REST API and this MCP server, with exactly the same rights in both places. They are sent in the header `x-api-key`.

- The **master key** is set in the server's configuration (`ApiKeys:MasterKey`). It can do everything, also manage keys and search the log.
- **Issued keys** are created with `keys_create`. They can read recipes, categories and the status, but can't use `keys_*` or `logs_search`.

All `keys_*` tools can only be used with the master key.

## Fields
| Field | Meaning | Rules |
|---|---|---|
| `id` | The key's id (GUID). | Set by the server. |
| `name` | Identifies the key, e.g. the client that uses it. | Required, at most 200 characters. |
| `keyPreview` | The first characters of the key, e.g. `ak_1a2b3c4d5…`, to recognise it. | Set by the server. |
| `isActive` | False disables the key immediately. | Default true. |
| `contactName` | Optional contact person. | At most 200 characters. |
| `contactNote` | Optional note, e.g. what the key is used for. | At most 1000 characters. |
| `expiresAt` | Optional expiry time (UTC). After it, the key is rejected. | Null = never expires. |
| `rolledOverAt` | When the key last got a new value (UTC). | Set by `keys_rollover`. |
| `createdAt`, `updatedAt` | Created and last changed (UTC). | Set by the server. |
| `key` | The raw key. | Only in the response from `keys_create` and `keys_rollover`. |

## Rules
- The raw key is only shown once, in the response from `keys_create` or `keys_rollover`. The server stores only a hash, so it can't be retrieved later. Give it directly to the user and don't repeat it later in the conversation.
- Disabling (`isActive: false`), expiry, deletion and rollover take effect immediately, both in the API and in MCP.
- `keys_update` overwrites all fields. Fields left out are cleared, so get the key with `keys_get_by_id` first.

## Workflows
### Issue a key
1. `keys_get_all`: check that a key for the same client doesn't already exist.
2. `keys_create` with `name` and, if the user wants, `contactName`, `contactNote` and `expiresAt`.
3. Give the user the raw `key` from the response and tell them it is shown only this once.

The prompt `keys_issue` does the same.

### Roll over a key
1. `keys_get_all`: find the key's `id`.
2. Confirm with the user: the old value stops working immediately.
3. `keys_rollover` with the `id`, and give the user the new raw `key`.

## Example
`keys_create` with `{ "request": { "name": "Kitchen tablet" } }` → `{ "key": "ak_…", "id": "…", "name": "Kitchen tablet", "keyPreview": "ak_1a2b3c4d5…", "isActive": true, … }`
