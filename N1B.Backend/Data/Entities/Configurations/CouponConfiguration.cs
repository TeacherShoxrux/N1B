using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable("coupons");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasMaxLength(100);

        builder.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(15);

        builder.HasIndex(x => x.Code);

        builder.Property(x => x.StartDate)
            .HasColumnName("start_date")
            .HasColumnType("date");

        builder.Property(x => x.ExpireDate)
            .HasColumnName("expire_date")
            .HasColumnType("date");

        builder.Property(x => x.MinPurchase)
            .HasColumnName("min_purchase")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.MaxDiscount)
            .HasColumnName("max_discount")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.Discount)
            .HasColumnName("discount")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.DiscountType)
            .HasColumnName("discount_type")
            .HasMaxLength(15)
            .HasDefaultValue("percentage")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(x => x.CouponType)
            .HasColumnName("coupon_type")
            .HasMaxLength(255)
            .HasDefaultValue("default")
            .IsRequired();

        builder.Property(x => x.Limit)
            .HasColumnName("limit");

        builder.Property(x => x.CustomerId)
            .HasColumnName("customer_id");

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}