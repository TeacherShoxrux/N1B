using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class TrackDeliverymanConfiguration : IEntityTypeConfiguration<TrackDeliveryman>
{
    public void Configure(EntityTypeBuilder<TrackDeliveryman> builder)
    {
        builder.ToTable("track_deliverymen");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.OrderId)
            .HasColumnName("order_id");

        builder.HasIndex(x => x.OrderId);

        builder.Property(x => x.DeliveryManId)
            .HasColumnName("delivery_man_id");

        builder.HasIndex(x => x.DeliveryManId);

        builder.Property(x => x.Longitude)
            .HasColumnName("longitude")
            .HasMaxLength(20);

        builder.Property(x => x.Latitude)
            .HasColumnName("latitude")
            .HasMaxLength(20);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}