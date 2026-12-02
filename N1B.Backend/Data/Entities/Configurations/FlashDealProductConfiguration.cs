using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class FlashDealProductConfiguration : IEntityTypeConfiguration<FlashDealProduct>
{
    public void Configure(EntityTypeBuilder<FlashDealProduct> builder)
    {
        builder.ToTable("flash_deal_products");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.FlashDealId)
            .HasColumnName("flash_deal_id");

        builder.HasIndex(x => x.FlashDealId);

        builder.Property(x => x.ProductId)
            .HasColumnName("product_id");

        builder.HasIndex(x => x.ProductId);

        builder.Property(x => x.Discount)
            .HasColumnName("discount")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.DiscountType)
            .HasColumnName("discount_type")
            .HasMaxLength(255);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}