using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("conversations");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.UserId)
            .HasColumnName("user_id");

        builder.Property(x => x.Message)
            .HasColumnName("message")
            .HasColumnType("text");

        builder.Property(x => x.Reply)
            .HasColumnName("reply")
            .HasColumnType("text");

        builder.Property(x => x.Checked)
            .HasColumnName("checked")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.Image)
            .HasColumnName("image")
            .HasColumnType("text");

        builder.Property(x => x.IsReply)
            .HasColumnName("is_reply")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}