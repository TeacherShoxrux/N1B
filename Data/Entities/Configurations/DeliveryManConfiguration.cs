using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class DeliveryManConfiguration : IEntityTypeConfiguration<DeliveryMan>
{
    public void Configure(EntityTypeBuilder<DeliveryMan> builder)
    {
        builder.ToTable("delivery_men");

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

        builder.Property(x => x.Phone)
            .HasColumnName("phone")
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(x => x.Phone).IsUnique();

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .HasMaxLength(100);

        builder.Property(x => x.IdentityNumber)
            .HasColumnName("identity_number")
            .HasMaxLength(30);

        builder.Property(x => x.IdentityType)
            .HasColumnName("identity_type")
            .HasMaxLength(50);

        builder.Property(x => x.IdentityImage)
            .HasColumnName("identity_image")
            .HasColumnType("text");

        builder.Property(x => x.Image)
            .HasColumnName("image")
            .HasMaxLength(100);

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(x => x.Password)
            .HasColumnName("password")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.AuthToken)
            .HasColumnName("auth_token")
            .HasMaxLength(255);

        builder.Property(x => x.FcmToken)
            .HasColumnName("fcm_token")
            .HasMaxLength(255);

        builder.Property(x => x.BranchId)
            .HasColumnName("branch_id")
            .HasDefaultValue(1L)
            .IsRequired();

        builder.Property(x => x.ApplicationStatus)
            .HasColumnName("application_status")
            .HasMaxLength(255)
            .HasDefaultValue("approved")
            .IsRequired();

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
            .HasDefaultValue("en")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}