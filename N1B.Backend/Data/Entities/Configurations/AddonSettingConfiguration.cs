using GroFresh.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GroFresh.Infrastructure.Persistence.Configurations;

public class AddonSettingConfiguration : IEntityTypeConfiguration<AddonSetting>
{
    public void Configure(EntityTypeBuilder<AddonSetting> builder)
    {
        builder.ToTable("addon_settings");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("uuid");

        builder.Property(x => x.KeyName)
            .HasColumnName("key_name")
            .HasMaxLength(191);

        builder.Property(x => x.LiveValues)
            .HasColumnName("live_values")
            .HasColumnType("text");

        builder.Property(x => x.TestValues)
            .HasColumnName("test_values")
            .HasColumnType("text");

        builder.Property(x => x.SettingsType)
            .HasColumnName("settings_type")
            .HasMaxLength(255);

        builder.Property(x => x.Mode)
            .HasColumnName("mode")
            .HasMaxLength(20)
            .HasDefaultValue("live")
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(x => x.AdditionalData)
            .HasColumnName("additional_data")
            .HasColumnType("jsonb");

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}