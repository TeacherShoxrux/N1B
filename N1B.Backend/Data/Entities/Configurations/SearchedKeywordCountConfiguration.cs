using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class SearchedKeywordCountConfiguration : IEntityTypeConfiguration<SearchedKeywordCount>
{
    public void Configure(EntityTypeBuilder<SearchedKeywordCount> builder)
    {
        builder.ToTable("searched_keyword_counts");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.RecentSearchId)
            .HasColumnName("recent_search_id");

        builder.HasIndex(x => x.RecentSearchId);

        builder.Property(x => x.KeywordCount)
            .HasColumnName("keyword_count")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}