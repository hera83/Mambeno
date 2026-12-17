using api.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api.Data.Configurations;

public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.HasIndex(x => x.MambenoId).IsUnique();
        builder.HasIndex(x => x.LastFetchedAt);
        builder.Property(x => x.Title).HasMaxLength(500);
        builder.Property(x => x.Slug).HasMaxLength(500);
        builder.Property(x => x.SourceUrl).HasMaxLength(1000);
        builder.Property(x => x.ImageUrl).HasMaxLength(1000);
        builder.Property(x => x.ServingsDescription).HasMaxLength(200);

        // Join-tabellen mellem opskrifter og kategorier.
        builder.HasMany(x => x.Categories)
            .WithMany(x => x.Recipes)
            .UsingEntity(
                "RecipeCategories",
                category => category.HasOne(typeof(Category)).WithMany().HasForeignKey("CategoryId").OnDelete(DeleteBehavior.Cascade),
                recipe => recipe.HasOne(typeof(Recipe)).WithMany().HasForeignKey("RecipeId").OnDelete(DeleteBehavior.Cascade),
                join => join.HasKey("RecipeId", "CategoryId"));
    }
}
