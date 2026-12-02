using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class OrderPartialPaymentConfiguration : IEntityTypeConfiguration<OrderPartialPayment>
{
    public void Configure(EntityTypeBuilder<OrderPartialPayment> builder)
    {
        builder.ToTable("order_partial_payments");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.OrderId)
            .HasColumnName("order_id")
            .IsRequired();

        builder.HasIndex(x => x.OrderId);

        builder.Property(x => x.PaidWith)
            .HasColumnName("paid_with")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.PaidAmount)
            .HasColumnName("paid_amount")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.DueAmount)
            .HasColumnName("due_amount")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}