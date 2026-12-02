using GroFresh.WebApi.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GroFresh.WebApi.Data.Entities.Configurations;

public class AdminConfiguration : IEntityTypeConfiguration<Admin>
{
    public void Configure(EntityTypeBuilder<Admin> builder)
    {
        builder.ToTable("admins");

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
            .HasMaxLength(20);

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(x => x.Email).IsUnique();

        builder.Property(x => x.IdentityImage)
            .HasColumnName("identity_image")
            .HasMaxLength(255);

        builder.Property(x => x.IdentityType)
            .HasColumnName("identity_type")
            .HasMaxLength(255);

        builder.Property(x => x.IdentityNumber)
            .HasColumnName("identity_number")
            .HasMaxLength(255);

        builder.Property(x => x.Image)
            .HasColumnName("image")
            .HasMaxLength(100);

        builder.Property(x => x.Password)
            .HasColumnName("password")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.RememberToken)
            .HasColumnName("remember_token")
            .HasMaxLength(100);

        builder.Property(x => x.FcmToken)
            .HasColumnName("fcm_token")
            .HasMaxLength(255);

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(x => x.AdminRoleId)
            .HasColumnName("admin_role_id")
            .HasDefaultValue(2L)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}