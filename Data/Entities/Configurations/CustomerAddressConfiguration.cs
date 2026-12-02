using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class CustomerAddressConfiguration : IEntityTypeConfiguration<CustomerAddress>
{
    public void Configure(EntityTypeBuilder<CustomerAddress> builder)
    {
        builder.ToTable("customer_addresses");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.AddressType)
            .HasColumnName("address_type")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.ContactPersonNumber)
            .HasColumnName("contact_person_number")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Address)
            .HasColumnName("address")
            .HasMaxLength(250);

        builder.Property(x => x.Latitude)
            .HasColumnName("latitude")
            .HasMaxLength(255);

        builder.Property(x => x.Longitude)
            .HasColumnName("longitude")
            .HasMaxLength(255);

        builder.Property(x => x.UserId)
            .HasColumnName("user_id");

        builder.HasIndex(x => x.UserId);

        builder.Property(x => x.IsGuest)
            .HasColumnName("is_guest")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.ContactPersonName)
            .HasColumnName("contact_person_name")
            .HasMaxLength(100);

        builder.Property(x => x.Road)
            .HasColumnName("road")
            .HasMaxLength(255);

        builder.Property(x => x.House)
            .HasColumnName("house")
            .HasMaxLength(255);

        builder.Property(x => x.Floor)
            .HasColumnName("floor")
            .HasMaxLength(255);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}