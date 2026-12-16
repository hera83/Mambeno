# RecipeSyncRuns (repository)

**Formål:** Historikken over opskrifts-sync'ens kørsler. Bruges også til at regne ud, hvornår næste kørsel skal ske, og af health-endpointet.
**Brug det når:** opgaven skal starte eller afslutte en kørsel eller finde den seneste (vellykkede) kørsel.
**Brug det ikke til:** selve synkroniseringen (det er `IRecipeSyncManager`).
**Tabeller/filer:** `RecipeSyncRuns`

## Metoder
| Metode | Beskrivelse |
|---|---|
| `MarkInterruptedAsync()` | Kørsler med status `Running` (appen blev stoppet undervejs) får status `Failed`. Returnerer antallet. |
| `StartAsync()` | Opretter en kørsel med status `Running` og returnerer den. |
| `FinishAsync(int id, FinishRecipeSyncRunDto dto)` | Gemmer status, tællere, `DeletionsSkipped` og beskeden (højst 4000 tegn) og sætter `FinishedAt`. `false`, hvis kørslen ikke findes. |
| `GetLatestAsync()` | Den senest startede kørsel, eller `null`. |
| `GetLastSuccessfulAsync()` | Den senest startede kørsel med status `Succeeded`, eller `null`. |

## Faldgruber
- `FinishAsync` bruger `ExecuteUpdate`, så ændringer fra en fejlet batch i samme `DbContext` aldrig gemmes sammen med status.
- Tidspunkterne er UTC, men kommer ud af SQLite med `DateTimeKind.Unspecified`. Brug `DateTime.SpecifyKind(..., DateTimeKind.Utc)` før visning.
