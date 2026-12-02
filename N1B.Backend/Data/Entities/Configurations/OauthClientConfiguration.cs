using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class OauthClientConfiguration : IEntityTypeConfiguration<OauthClient>
{
    public void Configure(EntityTypeBuilder<OauthClient> builder)
    {
        builder.ToTable("oauth_clients");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.UserId)
            .HasColumnName("user_id");

        builder.HasIndex(x => x.UserId);

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.Secret)
            .HasColumnName("secret")
            .HasMaxLength(100);

        builder.Property(x => x.Provider)
            .HasColumnName("provider")
            .HasMaxLength(255);

        builder.Property(x => x.Redirect)
            .HasColumnName("redirect")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(x => x.PersonalAccessClient)
            .HasColumnName("personal_access_client")
            .IsRequired();

        builder.Property(x => x.PasswordClient)
            .HasColumnName("password_client")
            .IsRequired();

        builder.Property(x => x.Revoked)
            .HasColumnName("revoked")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");
    }
}