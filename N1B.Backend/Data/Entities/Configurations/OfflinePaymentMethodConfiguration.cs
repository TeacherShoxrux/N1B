using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class OfflinePaymentMethodConfiguration : IEntityTypeConfiguration<OfflinePaymentMethod>
{
    public void Configure(EntityTypeBuilder<OfflinePaymentMethod> builder)
    {
        builder.ToTable("offline_payment_methods");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.MethodName)
            .HasColumnName("method_name")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.MethodFields)
            .HasColumnName("method_fields")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(x => x.PaymentNote)
            .HasColumnName("payment_note")
            .HasMaxLength(255);

        builder.Property(x => x.MethodInformations)
            .HasColumnName("method_informations")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasDefaultValue(1)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}