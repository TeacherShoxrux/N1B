using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class SearchedDataConfiguration : IEntityTypeConfiguration<SearchedData>
{
    public void Configure(EntityTypeBuilder<SearchedData> builder)
    {
        builder.ToTable("searched_data");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.HasIndex(x => x.UserId);

        builder.Property(x => x.CategoryId)
            .HasColumnName("category_id");

        builder.HasIndex(x => x.CategoryId);

        builder.Property(x => x.Attribute)
            .HasColumnName("attribute")
            .HasMaxLength(255);

        builder.Property(x => x.AttributeId)
            .HasColumnName("attribute_id");

        builder.HasIndex(x => x.AttributeId);

        builder.Property(x => x.ResponseDataCount)
            .HasColumnName("response_data_count")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(x => x.Volume)
            .HasColumnName("volume")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}