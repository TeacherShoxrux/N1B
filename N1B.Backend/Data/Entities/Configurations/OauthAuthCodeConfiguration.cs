using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class OauthAuthCodeConfiguration : IEntityTypeConfiguration<OauthAuthCode>
{
    public void Configure(EntityTypeBuilder<OauthAuthCode> builder)
    {
        builder.ToTable("oauth_auth_codes");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasMaxLength(100)
            .ValueGeneratedNever();

        builder.Property(x => x.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.HasIndex(x => x.UserId);

        builder.Property(x => x.ClientId)
            .HasColumnName("client_id")
            .IsRequired();

        builder.Property(x => x.Scopes)
            .HasColumnName("scopes")
            .HasColumnType("text");

        builder.Property(x => x.Revoked)
            .HasColumnName("revoked")
            .IsRequired();

        builder.Property(x => x.ExpiresAt)
            .HasColumnName("expires_at");
    }
}