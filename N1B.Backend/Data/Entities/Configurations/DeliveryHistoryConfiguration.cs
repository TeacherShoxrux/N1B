using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class DeliveryHistoryConfiguration : IEntityTypeConfiguration<DeliveryHistory>
{
    public void Configure(EntityTypeBuilder<DeliveryHistory> builder)
    {
        builder.ToTable("delivery_histories");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.OrderId)
            .HasColumnName("order_id");

        builder.HasIndex(x => x.OrderId);

        builder.Property(x => x.DeliverymanId)
            .HasColumnName("deliveryman_id");

        builder.HasIndex(x => x.DeliverymanId);

        builder.Property(x => x.Time)
            .HasColumnName("time");

        builder.Property(x => x.Longitude)
            .HasColumnName("longitude")
            .HasMaxLength(255);

        builder.Property(x => x.Latitude)
            .HasColumnName("latitude")
            .HasMaxLength(255);

        builder.Property(x => x.Location)
            .HasColumnName("location")
            .HasMaxLength(255);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}