using api.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api.Data.Configurations;

public class IngredientClassificationConfiguration : IEntityTypeConfiguration<IngredientClassification>
{
    public void Configure(EntityTypeBuilder<IngredientClassification> builder)
    {
        // Mambenos ingrediens-id, ikke en autonummerering.
        builder.Property(x => x.Id).ValueGeneratedNever();
    }
}
