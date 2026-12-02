using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.UserId)
            .HasColumnName("user_id");

        builder.HasIndex(x => x.UserId);

        builder.Property(x => x.IsGuest)
            .HasColumnName("is_guest")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.OrderAmount)
            .HasColumnName("order_amount")
            .HasColumnType("numeric(24,18)")
            .IsRequired();

        builder.Property(x => x.CouponDiscountAmount)
            .HasColumnName("coupon_discount_amount")
            .HasColumnType("numeric(24,18)")
            .IsRequired();

        builder.Property(x => x.CouponDiscountTitle)
            .HasColumnName("coupon_discount_title")
            .HasMaxLength(255);

        builder.Property(x => x.PaymentStatus)
            .HasColumnName("payment_status")
            .HasMaxLength(255)
            .HasDefaultValue("unpaid")
            .IsRequired();

        builder.Property(x => x.OrderStatus)
            .HasColumnName("order_status")
            .HasMaxLength(255)
            .HasDefaultValue("pending")
            .IsRequired();

        builder.HasIndex(x => x.OrderStatus);

        builder.Property(x => x.TotalTaxAmount)
            .HasColumnName("total_tax_amount")
            .HasColumnType("numeric(24,18)")
            .IsRequired();

        builder.Property(x => x.PaymentMethod)
            .HasColumnName("payment_method")
            .HasMaxLength(30);

        builder.Property(x => x.TransactionReference)
            .HasColumnName("transaction_reference")
            .HasMaxLength(30);

        builder.Property(x => x.DeliveryAddressId)
            .HasColumnName("delivery_address_id");

        builder.Property(x => x.Checked)
            .HasColumnName("checked")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.DeliveryManId)
            .HasColumnName("delivery_man_id");

        builder.HasIndex(x => x.DeliveryManId);

        builder.Property(x => x.DeliveryCharge)
            .HasColumnName("delivery_charge")
            .HasColumnType("numeric(24,18)")
            .IsRequired();

        builder.Property(x => x.OrderNote)
            .HasColumnName("order_note")
            .HasColumnType("text");

        builder.Property(x => x.CouponCode)
            .HasColumnName("coupon_code")
            .HasMaxLength(255);

        builder.Property(x => x.OrderType)
            .HasColumnName("order_type")
            .HasMaxLength(255)
            .HasDefaultValue("delivery")
            .IsRequired();

        builder.Property(x => x.BranchId)
            .HasColumnName("branch_id")
            .HasDefaultValue(1L)
            .IsRequired();

        builder.HasIndex(x => x.BranchId);

        builder.Property(x => x.TimeSlotId)
            .HasColumnName("time_slot_id");

        builder.Property(x => x.Date)
            .HasColumnName("date")
            .HasColumnType("date");

        builder.Property(x => x.DeliveryDate)
            .HasColumnName("delivery_date")
            .HasColumnType("date");

        builder.Property(x => x.Callback)
            .HasColumnName("callback")
            .HasMaxLength(255);

        builder.Property(x => x.ExtraDiscount)
            .HasColumnName("extra_discount")
            .HasColumnType("numeric(24,18)")
            .IsRequired();

        builder.Property(x => x.DeliveryAddress)
            .HasColumnName("delivery_address")
            .HasColumnType("text");

        builder.Property(x => x.PaymentBy)
            .HasColumnName("payment_by")
            .HasMaxLength(255);

        builder.Property(x => x.PaymentNote)
            .HasColumnName("payment_note")
            .HasMaxLength(255);

        builder.Property(x => x.FreeDeliveryAmount)
            .HasColumnName("free_delivery_amount")
            .HasColumnType("numeric(24,18)")
            .IsRequired();

        builder.Property(x => x.WeightChargeAmount)
            .HasColumnName("weight_charge_amount")
            .HasColumnType("numeric(24,18)")
            .IsRequired();

        builder.Property(x => x.BringChangeAmount)
            .HasColumnName("bring_change_amount")
            .HasColumnType("numeric(24,18)")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}