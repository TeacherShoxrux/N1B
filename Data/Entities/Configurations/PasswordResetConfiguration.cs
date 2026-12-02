using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class PasswordResetConfiguration : IEntityTypeConfiguration<PasswordReset>
{
    public void Configure(EntityTypeBuilder<PasswordReset> builder)
    {
        builder.ToTable("password_resets");

        builder.HasKey(x => x.EmailOrPhone);
        builder.Property(x => x.EmailOrPhone)
            .HasColumnName("email_or_phone")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.Token)
            .HasColumnName("token")
            .HasMaxLength(255)
            .IsRequired();

        builder.HasIndex(x => x.Token);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.OtpHitCount)
            .HasColumnName("otp_hit_count")
            .HasDefaultValue((short)0)
            .IsRequired();

        builder.Property(x => x.IsTempBlocked)
            .HasColumnName("is_temp_blocked")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.TempBlockTime)
            .HasColumnName("temp_block_time");
    }
}