using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class OfflinePaymentConfiguration : IEntityTypeConfiguration<OfflinePayment>
{
    public void Configure(EntityTypeBuilder<OfflinePayment> builder)
    {
        builder.ToTable("offline_payments");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.OrderId)
            .HasColumnName("order_id")
            .IsRequired();

        builder.HasIndex(x => x.OrderId);

        builder.Property(x => x.PaymentInfo)
            .HasColumnName("payment_info")
            .HasColumnType("text");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasDefaultValue((short)0)
            .IsRequired();

        builder.Property(x => x.DeniedNote)
            .HasColumnName("denied_note")
            .HasMaxLength(255);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}