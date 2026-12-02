using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class PaymentRequestConfiguration : IEntityTypeConfiguration<PaymentRequest>
{
    public void Configure(EntityTypeBuilder<PaymentRequest> builder)
    {
        builder.ToTable("payment_requests");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("uuid")
            .ValueGeneratedNever();

        builder.Property(x => x.PayerId)
            .HasColumnName("payer_id")
            .HasMaxLength(64);

        builder.HasIndex(x => x.PayerId);

        builder.Property(x => x.ReceiverId)
            .HasColumnName("receiver_id")
            .HasMaxLength(64);

        builder.Property(x => x.PaymentAmount)
            .HasColumnName("payment_amount")
            .HasColumnType("numeric(24,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.GatewayCallbackUrl)
            .HasColumnName("gateway_callback_url")
            .HasMaxLength(191);

        builder.Property(x => x.SuccessHook)
            .HasColumnName("success_hook")
            .HasMaxLength(100);

        builder.Property(x => x.FailureHook)
            .HasColumnName("failure_hook")
            .HasMaxLength(100);

        builder.Property(x => x.TransactionId)
            .HasColumnName("transaction_id")
            .HasMaxLength(100);

        builder.HasIndex(x => x.TransactionId);

        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasMaxLength(20)
            .HasDefaultValue("UZS")
            .IsRequired();

        builder.Property(x => x.PaymentMethod)
            .HasColumnName("payment_method")
            .HasMaxLength(50);

        builder.Property(x => x.AdditionalData)
            .HasColumnName("additional_data")
            .HasColumnType("jsonb");

        builder.Property(x => x.IsPaid)
            .HasColumnName("is_paid")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.PayerInformation)
            .HasColumnName("payer_information")
            .HasColumnType("jsonb");

        builder.Property(x => x.ExternalRedirectLink)
            .HasColumnName("external_redirect_link")
            .HasMaxLength(255);

        builder.Property(x => x.ReceiverInformation)
            .HasColumnName("receiver_information")
            .HasColumnType("jsonb");

        builder.Property(x => x.AttributeId)
            .HasColumnName("attribute_id")
            .HasMaxLength(64);

        builder.Property(x => x.Attribute)
            .HasColumnName("attribute")
            .HasMaxLength(255);

        builder.Property(x => x.PaymentPlatform)
            .HasColumnName("payment_platform")
            .HasMaxLength(255);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}