using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(255);

        builder.HasIndex(x => x.Name);

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasColumnType("text");

        builder.Property(x => x.Image)
            .HasColumnName("image")
            .HasColumnType("jsonb");

        builder.Property(x => x.Price)
            .HasColumnName("price")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.Variations)
            .HasColumnName("variations")
            .HasColumnType("jsonb");

        builder.Property(x => x.Tax)
            .HasColumnName("tax")
            .HasColumnType("numeric(8,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasIndex(x => x.Status);

        builder.Property(x => x.Attributes)
            .HasColumnName("attributes")
            .HasColumnType("jsonb");

        builder.Property(x => x.CategoryIds)
            .HasColumnName("category_ids")
            .HasColumnType("jsonb");

        builder.Property(x => x.ChoiceOptions)
            .HasColumnName("choice_options")
            .HasColumnType("jsonb");

        builder.Property(x => x.Discount)
            .HasColumnName("discount")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.DiscountType)
            .HasColumnName("discount_type")
            .HasMaxLength(20)
            .HasDefaultValue("percent")
            .IsRequired();

        builder.Property(x => x.TaxType)
            .HasColumnName("tax_type")
            .HasMaxLength(20)
            .HasDefaultValue("percent")
            .IsRequired();

        builder.Property(x => x.Unit)
            .HasColumnName("unit")
            .HasMaxLength(255)
            .HasDefaultValue("pc")
            .IsRequired();

        builder.Property(x => x.TotalStock)
            .HasColumnName("total_stock")
            .HasDefaultValue(0L)
            .IsRequired();

        builder.Property(x => x.Capacity)
            .HasColumnName("capacity")
            .HasColumnType("numeric(8,2)");

        builder.Property(x => x.DailyNeeds)
            .HasColumnName("daily_needs")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.PopularityCount)
            .HasColumnName("popularity_count")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(x => x.IsFeatured)
            .HasColumnName("is_featured")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.ViewCount)
            .HasColumnName("view_count")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(x => x.MaximumOrderQuantity)
            .HasColumnName("maximum_order_quantity")
            .HasDefaultValue(10)
            .IsRequired();

        builder.Property(x => x.Weight)
            .HasColumnName("weight")
            .HasColumnType("numeric(8,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}