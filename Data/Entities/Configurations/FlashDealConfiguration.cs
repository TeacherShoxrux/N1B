using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class FlashDealConfiguration : IEntityTypeConfiguration<FlashDeal>
{
    public void Configure(EntityTypeBuilder<FlashDeal> builder)
    {
        builder.ToTable("flash_deals");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasMaxLength(255);

        builder.Property(x => x.StartDate)
            .HasColumnName("start_date")
            .HasColumnType("date");

        builder.Property(x => x.EndDate)
            .HasColumnName("end_date")
            .HasColumnType("date");

        builder.Property(x => x.DealType)
            .HasColumnName("deal_type")
            .HasMaxLength(255);

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.Featured)
            .HasColumnName("featured")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.Image)
            .HasColumnName("image")
            .HasMaxLength(255);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}