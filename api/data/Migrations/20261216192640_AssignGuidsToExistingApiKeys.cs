using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.data.Migrations
{
    /// <inheritdoc />
    public partial class AssignGuidsToExistingApiKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Data-migration (håndskrevet, se api/.claude/CLAUDE.md). ConvertApiKeyIdsToGuid genopbygger tabellen og kopierer
            // de gamle heltals-id'er over i GUID-kolonnen som tekst ("1", "2" …). Eksisterende nøgler får derfor rigtige
            // GUID'er (version 4, store bogstaver, som EF gemmer dem), og UpdatedAt sættes til CreatedAt.
            // Nøglerne virker uændret, for de slås op på hash.
            migrationBuilder.Sql("""
                UPDATE "ApiKeys"
                SET "Id" = hex(randomblob(4)) || '-' || hex(randomblob(2)) || '-4' || substr(hex(randomblob(2)), 2) || '-' ||
                           substr('89AB', 1 + (abs(random()) % 4), 1) || substr(hex(randomblob(2)), 2) || '-' || hex(randomblob(6))
                WHERE length("Id") <> 36;
                """);
            migrationBuilder.Sql("""UPDATE "ApiKeys" SET "UpdatedAt" = "CreatedAt" WHERE "UpdatedAt" < "CreatedAt";""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // GUID'erne kan ikke blive til heltal igen. Nøglerne får fortløbende heltal fra rowid, før
            // ConvertApiKeyIdsToGuid.Down skifter kolonnen tilbage til INTEGER.
            migrationBuilder.Sql("""UPDATE "ApiKeys" SET "Id" = rowid;""");
        }
    }
}
