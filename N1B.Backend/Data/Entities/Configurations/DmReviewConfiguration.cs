using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class DmReviewConfiguration : IEntityTypeConfiguration<DmReview>
{
    public void Configure(EntityTypeBuilder<DmReview> builder)
    {
        builder.ToTable("d_m_reviews");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.DeliveryManId)
            .HasColumnName("delivery_man_id")
            .IsRequired();

        builder.HasIndex(x => x.DeliveryManId);

        builder.Property(x => x.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(x => x.OrderId)
            .HasColumnName("order_id")
            .IsRequired();

        builder.HasIndex(x => x.OrderId);

        builder.Property(x => x.Comment)
            .HasColumnName("comment")
            .HasColumnType("text");

        builder.Property(x => x.Attachment)
            .HasColumnName("attachment")
            .HasMaxLength(255);

        builder.Property(x => x.Rating)
            .HasColumnName("rating")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}