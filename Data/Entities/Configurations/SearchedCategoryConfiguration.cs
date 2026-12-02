using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class SearchedCategoryConfiguration : IEntityTypeConfiguration<SearchedCategory>
{
    public void Configure(EntityTypeBuilder<SearchedCategory> builder)
    {
        builder.ToTable("searched_categories");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.RecentSearchId)
            .HasColumnName("recent_search_id");

        builder.HasIndex(x => x.RecentSearchId);

        builder.Property(x => x.CategoryId)
            .HasColumnName("category_id");

        builder.HasIndex(x => x.CategoryId);

        builder.Property(x => x.UserId)
            .HasColumnName("user_id");

        builder.HasIndex(x => x.UserId);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}
