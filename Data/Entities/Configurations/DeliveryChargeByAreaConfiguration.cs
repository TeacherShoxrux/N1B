using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class DeliveryChargeByAreaConfiguration : IEntityTypeConfiguration<DeliveryChargeByArea>
{
    public void Configure(EntityTypeBuilder<DeliveryChargeByArea> builder)
    {
        builder.ToTable("delivery_charge_by_areas");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.BranchId)
            .HasColumnName("branch_id")
            .IsRequired();

        builder.HasIndex(x => x.BranchId);

        builder.Property(x => x.AreaName)
            .HasColumnName("area_name")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.DeliveryCharge)
            .HasColumnName("delivery_charge")
            .HasColumnType("numeric(18,2)")
            .HasDefaultValue(0m)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}
