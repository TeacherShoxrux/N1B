using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class ProductSearchedByUserConfiguration : IEntityTypeConfiguration<ProductSearchedByUser>
{
    public void Configure(EntityTypeBuilder<ProductSearchedByUser> builder)
    {
        builder.ToTable("product_searched_by_user");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.UserId)
            .HasColumnName("user_id");

        builder.HasIndex(x => x.UserId);

        builder.Property(x => x.ProductId)
            .HasColumnName("product_id");

        builder.HasIndex(x => x.ProductId);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}