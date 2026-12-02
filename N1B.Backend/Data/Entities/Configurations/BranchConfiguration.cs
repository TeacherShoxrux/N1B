using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("branches");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.RestaurantId)
            .HasColumnName("restaurant_id");

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(255);

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .HasMaxLength(255);

        builder.Property(x => x.Phone)
            .HasColumnName("phone")
            .HasMaxLength(255);

        builder.Property(x => x.Password)
            .HasColumnName("password")
            .HasMaxLength(255);

        builder.Property(x => x.Latitude)
            .HasColumnName("latitude")
            .HasMaxLength(255);

        builder.Property(x => x.Longitude)
            .HasColumnName("longitude")
            .HasMaxLength(255);

        builder.Property(x => x.Address)
            .HasColumnName("address")
            .HasColumnType("text");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(x => x.Coverage)
            .HasColumnName("coverage")
            .HasDefaultValue(1)
            .IsRequired();

        builder.Property(x => x.RememberToken)
            .HasColumnName("remember_token")
            .HasMaxLength(255);

        builder.Property(x => x.Image)
            .HasColumnName("image")
            .HasMaxLength(255);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}