# ApiKeys (repository)

**Formål:** De udstedte API-nøgler (`x-api-key`). Master-nøglen står i konfigurationen (`ApiKeys:MasterKey`) og ikke her.
**Brug det når:** opgaven handler om at slå en nøgle op, udstede, rette, rulle over eller slette nøgler.
**Brug det ikke til:** master-nøglen (konfiguration) eller adgangskontrol (det gør `ApiKeyAuthenticationHandler` og policies).
**Tabeller/filer:** `ApiKeys`

## Metoder
| Metode | Beskrivelse |
|---|---|
| `GetAllAsync()` | Alle nøgler sorteret efter navn. |
| `GetByIdAsync(Guid id)` | Én nøgle, eller `null`. |
| `GetValidByHashAsync(string keyHash)` | Aktiv, ikke-udløbet nøgle med det hash, eller `null`. Bruges kun af `ApiKeyAuthenticationHandler`. |
| `CreateAsync(CreateApiKeyDto dto)` | Genererer en rå nøgle, gemmer hash og preview og returnerer `IssuedApiKeyDto` med den rå nøgle. |
| `UpdateAsync(Guid id, UpdateApiKeyDto dto)` | Overskriver navn, aktiv-status, kontakt og udløb. `null`, hvis nøglen ikke findes. |
| `RolloverAsync(Guid id)` | Ny rå nøgle på samme række og `RolledOverAt` sat. Den gamle værdi virker ikke længere. `null`, hvis nøglen ikke findes. |
| `DeleteAsync(Guid id)` | `true`, hvis rækken fandtes. |

## Faldgruber
- Den rå nøgle gemmes aldrig. Kun `CreateAsync` og `RolloverAsync` returnerer den, og kun den ene gang.
- `ApiKeyDto` har aldrig `KeyHash`.
