using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class AiSettingConfiguration : IEntityTypeConfiguration<AiSetting>
{
    public void Configure(EntityTypeBuilder<AiSetting> builder)
    {
        builder.ToTable("ai_settings");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.AiName)
            .HasColumnName("ai_name")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.BaseUrl)
            .HasColumnName("base_url")
            .HasMaxLength(255);

        builder.Property(x => x.ApiKey)
            .HasColumnName("api_key")
            .HasColumnType("text");

        builder.Property(x => x.OrganizationId)
            .HasColumnName("organization_id")
            .HasMaxLength(255);

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}