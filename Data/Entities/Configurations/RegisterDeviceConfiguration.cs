using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class RegisterDeviceConfiguration : IEntityTypeConfiguration<RegisterDevice>
{
    public void Configure(EntityTypeBuilder<RegisterDevice> builder)
    {
        builder.ToTable("register_devices");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.HasIndex(x => x.UserId);

        builder.Property(x => x.UserType)
            .HasColumnName("user_type")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.IpAddress)
            .HasColumnName("ip_address")
            .HasMaxLength(255);

        builder.Property(x => x.BrowserName)
            .HasColumnName("browser_name")
            .HasMaxLength(255);

        builder.Property(x => x.BrowserVersion)
            .HasColumnName("browser_version")
            .HasMaxLength(255);

        builder.Property(x => x.DeviceType)
            .HasColumnName("device_type")
            .HasMaxLength(255);

        builder.Property(x => x.DevicePlatform)
            .HasColumnName("device_platform")
            .HasMaxLength(255);

        builder.Property(x => x.IsRobot)
            .HasColumnName("is_robot")
            .HasMaxLength(255)
            .HasDefaultValue("0")
            .IsRequired();

        builder.Property(x => x.UniqueIdentifier)
            .HasColumnName("unique_identifier")
            .HasMaxLength(255)
            .IsRequired();

        builder.HasIndex(x => x.UniqueIdentifier);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}