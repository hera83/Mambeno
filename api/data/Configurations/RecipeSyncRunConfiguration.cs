using api.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api.Data.Configurations;

public class RecipeSyncRunConfiguration : IEntityTypeConfiguration<RecipeSyncRun>
{
    public void Configure(EntityTypeBuilder<RecipeSyncRun> builder)
    {
        builder.HasIndex(x => x.StartedAt);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.Message).HasMaxLength(4000);
    }
}
