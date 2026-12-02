using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class DeliveryChargeSetupConfiguration : IEntityTypeConfiguration<DeliveryChargeSetup>
{
    public void Configure(EntityTypeBuilder<DeliveryChargeSetup> builder)
    {
        builder.ToTable("delivery_charge_setups");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.BranchId)
            .HasColumnName("branch_id")
            .IsRequired();

        builder.HasIndex(x => x.BranchId).IsUnique();

        builder.Property(x => x.DeliveryChargeType)
            .HasColumnName("delivery_charge_type")
            .HasMaxLength(255)
            .HasDefaultValue("distance")
            .IsRequired();

        builder.Property(x => x.DeliveryChargePerKilometer)
            .HasColumnName("delivery_charge_per_kilometer")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0m)
            .IsRequired();

        builder.Property(x => x.MinimumDeliveryCharge)
            .HasColumnName("minimum_delivery_charge")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0m)
            .IsRequired();

        builder.Property(x => x.MinimumDistanceForFreeDelivery)
            .HasColumnName("minimum_distance_for_free_delivery")
            .HasColumnType("double precision")
            .HasDefaultValue(0d)
            .IsRequired();

        builder.Property(x => x.FixedDeliveryCharge)
            .HasColumnName("fixed_delivery_charge")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0m)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}