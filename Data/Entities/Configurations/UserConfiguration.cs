using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.FName)
            .HasColumnName("f_name")
            .HasMaxLength(100);

        builder.Property(x => x.LName)
            .HasColumnName("l_name")
            .HasMaxLength(100);

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .HasMaxLength(100);

        builder.HasIndex(x => x.Email);

        builder.Property(x => x.Image)
            .HasColumnName("image")
            .HasMaxLength(100);

        builder.Property(x => x.IsPhoneVerified)
            .HasColumnName("is_phone_verified")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.EmailVerifiedAt)
            .HasColumnName("email_verified_at");

        builder.Property(x => x.Password)
            .HasColumnName("password")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.RememberToken)
            .HasColumnName("remember_token")
            .HasMaxLength(100);

        builder.Property(x => x.EmailVerificationToken)
            .HasColumnName("email_verification_token")
            .HasMaxLength(255);

        builder.Property(x => x.Phone)
            .HasColumnName("phone")
            .HasMaxLength(255);

        builder.HasIndex(x => x.Phone);

        builder.Property(x => x.IsBlock)
            .HasColumnName("is_block")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.CmFirebaseToken)
            .HasColumnName("cm_firebase_token")
            .HasMaxLength(255);

        builder.Property(x => x.TemporaryToken)
            .HasColumnName("temporary_token")
            .HasMaxLength(255);

        builder.Property(x => x.LoginMedium)
            .HasColumnName("login_medium")
            .HasMaxLength(255)
            .HasDefaultValue("general")
            .IsRequired();

        builder.Property(x => x.LoyaltyPoint)
            .HasColumnName("loyalty_point")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.WalletBalance)
            .HasColumnName("wallet_balance")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0.00m)
            .IsRequired();

        builder.Property(x => x.ReferralCode)
            .HasColumnName("referral_code")
            .HasMaxLength(255);

        builder.HasIndex(x => x.ReferralCode);

        builder.Property(x => x.ReferredBy)
            .HasColumnName("referred_by")
            .HasMaxLength(255);

        builder.Property(x => x.LoginHitCount)
            .HasColumnName("login_hit_count")
            .HasDefaultValue((short)0)
            .IsRequired();

        builder.Property(x => x.IsTempBlocked)
            .HasColumnName("is_temp_blocked")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.TempBlockTime)
            .HasColumnName("temp_block_time");

        builder.Property(x => x.LanguageCode)
            .HasColumnName("language_code")
            .HasMaxLength(255)
            .HasDefaultValue("uz")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}