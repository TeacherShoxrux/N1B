using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class LoyaltyTransactionConfiguration : IEntityTypeConfiguration<LoyaltyTransaction>
{
    public void Configure(EntityTypeBuilder<LoyaltyTransaction> builder)
    {
        builder.ToTable("loyalty_transactions");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.UserId)
            .HasColumnName("user_id");

        builder.HasIndex(x => x.UserId);

        builder.Property(x => x.TransactionId)
            .HasColumnName("transaction_id")
            .HasMaxLength(255);

        builder.HasIndex(x => x.TransactionId);

        builder.Property(x => x.Credit)
            .HasColumnName("credit")
            .HasColumnType("numeric(24,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.Debit)
            .HasColumnName("debit")
            .HasColumnType("numeric(24,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.Balance)
            .HasColumnName("balance")
            .HasColumnType("numeric(24,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.TransactionType)
            .HasColumnName("transaction_type")
            .HasMaxLength(191);

        builder.Property(x => x.Reference)
            .HasColumnName("reference")
            .HasMaxLength(191);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}