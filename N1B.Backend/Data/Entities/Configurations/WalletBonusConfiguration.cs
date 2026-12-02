using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class WalletBonusConfiguration : IEntityTypeConfiguration<WalletBonus>
{
    public void Configure(EntityTypeBuilder<WalletBonus> builder)
    {
        builder.ToTable("wallet_bonuses");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(255);

        builder.Property(x => x.BonusType)
            .HasColumnName("bonus_type")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.BonusAmount)
            .HasColumnName("bonus_amount")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.MinimumAddAmount)
            .HasColumnName("minimum_add_amount")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.MaximumBonusAmount)
            .HasColumnName("maximum_bonus_amount")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.StartDate)
            .HasColumnName("start_date")
            .HasColumnType("date");

        builder.Property(x => x.EndDate)
            .HasColumnName("end_date")
            .HasColumnType("date");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}