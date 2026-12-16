# Logs (repository)

**Formål:** Read-only søgning i applikationens log (`log.db`), som Serilog skriver.
**Brug det når:** opgaven skal finde log-linjer (fejlfinding, fx log-søgningen i API'et).
**Brug det ikke til:** at skrive i loggen (brug `ILogger<T>`) eller at rydde op (det gør `LogCleanupWorker`).
**Tabeller/filer:** `app_dbs/log.db`, tabellen `Logs` (oprettet af Serilog-sinken). Læses med ADO.NET, ikke EF Core.

## Metoder
| Metode | Beskrivelse |
|---|---|
| `SearchAsync(SearchLogsDto search)` | Filtrerer på level (præcis), tekst (delstreng i beskeden, uden forskel på store og små bogstaver for a-z), `FromUtc` (inklusiv) og `ToUtc` (eksklusiv). Nyeste først. Side fra 1, højst 500 pr. side. Findes `log.db` ikke, returneres en tom side. |

## Faldgruber
- Tidsstemplerne er tekst i UTC (`yyyy-MM-ddTHH:mm:ss.fff`), så tekst-sammenligning svarer til tids-sammenligning.
- Skriv aldrig i `log.db` herfra.
