using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class OrderDetailConfiguration : IEntityTypeConfiguration<OrderDetail>
{
    public void Configure(EntityTypeBuilder<OrderDetail> builder)
    {
        builder.ToTable("order_details");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.ProductId)
            .HasColumnName("product_id");

        builder.HasIndex(x => x.ProductId);

        builder.Property(x => x.OrderId)
            .HasColumnName("order_id");

        builder.HasIndex(x => x.OrderId);

        builder.Property(x => x.Price)
            .HasColumnName("price")
            .HasColumnType("numeric(24,18)")
            .IsRequired();

        builder.Property(x => x.ProductDetails)
            .HasColumnName("product_details")
            .HasColumnType("text");

        builder.Property(x => x.Variation)
            .HasColumnName("variation")
            .HasMaxLength(255);

        builder.Property(x => x.DiscountOnProduct)
            .HasColumnName("discount_on_product")
            .HasColumnType("numeric(18,2)");

        builder.Property(x => x.DiscountType)
            .HasColumnName("discount_type")
            .HasMaxLength(20)
            .HasDefaultValue("amount")
            .IsRequired();

        builder.Property(x => x.Quantity)
            .HasColumnName("quantity")
            .HasDefaultValue(1)
            .IsRequired();

        builder.Property(x => x.TaxAmount)
            .HasColumnName("tax_amount")
            .HasColumnType("numeric(24,18)")
            .IsRequired();

        builder.Property(x => x.Variant)
            .HasColumnName("variant")
            .HasMaxLength(255);

        builder.Property(x => x.Unit)
            .HasColumnName("unit")
            .HasMaxLength(255)
            .HasDefaultValue("pc")
            .IsRequired();

        builder.Property(x => x.IsStockDecreased)
            .HasColumnName("is_stock_decreased")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(x => x.TimeSlotId)
            .HasColumnName("time_slot_id");

        builder.Property(x => x.DeliveryDate)
            .HasColumnName("delivery_date")
            .HasColumnType("date");

        builder.Property(x => x.VatStatus)
            .HasColumnName("vat_status")
            .HasMaxLength(255)
            .HasDefaultValue("excluded")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}