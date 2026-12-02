using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class OrderChangeAmountConfiguration : IEntityTypeConfiguration<OrderChangeAmount>
{
    public void Configure(EntityTypeBuilder<OrderChangeAmount> builder)
    {
        builder.ToTable("order_change_amounts");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.OrderId)
            .HasColumnName("order_id")
            .IsRequired();

        builder.HasIndex(x => x.OrderId);

        builder.Property(x => x.OrderAmount)
            .HasColumnName("order_amount")
            .HasColumnType("numeric(20,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.PaidAmount)
            .HasColumnName("paid_amount")
            .HasColumnType("numeric(20,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}