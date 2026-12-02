using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class OrderDeliveryHistoryConfiguration : IEntityTypeConfiguration<OrderDeliveryHistory>
{
    public void Configure(EntityTypeBuilder<OrderDeliveryHistory> builder)
    {
        builder.ToTable("order_delivery_histories");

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

        builder.Property(x => x.StartTime)
            .HasColumnName("start_time");

        builder.Property(x => x.EndTime)
            .HasColumnName("end_time");

        builder.Property(x => x.StartLocation)
            .HasColumnName("start_location")
            .HasMaxLength(255);

        builder.Property(x => x.EndLocation)
            .HasColumnName("end_location")
            .HasMaxLength(255);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}