using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class SearchedKeywordUserConfiguration : IEntityTypeConfiguration<SearchedKeywordUser>
{
    public void Configure(EntityTypeBuilder<SearchedKeywordUser> builder)
    {
        builder.ToTable("searched_keyword_users");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.RecentSearchId)
            .HasColumnName("recent_search_id");

        builder.HasIndex(x => x.RecentSearchId);

        builder.Property(x => x.UserId)
            .HasColumnName("user_id");

        builder.HasIndex(x => x.UserId);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}