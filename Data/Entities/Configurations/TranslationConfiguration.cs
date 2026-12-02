using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class TranslationConfiguration : IEntityTypeConfiguration<Translation>
{
    public void Configure(EntityTypeBuilder<Translation> builder)
    {
        builder.ToTable("translations");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.TranslationableType)
            .HasColumnName("translationable_type")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.TranslationableId)
            .HasColumnName("translationable_id")
            .IsRequired();

        builder.Property(x => x.Locale)
            .HasColumnName("locale")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.Key)
            .HasColumnName("key")
            .HasMaxLength(255);

        builder.Property(x => x.Value)
            .HasColumnName("value")
            .HasColumnType("text");

        builder.HasIndex(x => new { x.TranslationableType, x.TranslationableId, x.Locale, x.Key });
    }
}