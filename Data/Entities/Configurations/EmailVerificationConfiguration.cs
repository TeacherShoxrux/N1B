using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class EmailVerificationConfiguration : IEntityTypeConfiguration<EmailVerification>
{
    public void Configure(EntityTypeBuilder<EmailVerification> builder)
    {
        builder.ToTable("email_verifications");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .HasMaxLength(255);

        builder.HasIndex(x => x.Email);

        builder.Property(x => x.Token)
            .HasColumnName("token")
            .HasMaxLength(255);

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

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}