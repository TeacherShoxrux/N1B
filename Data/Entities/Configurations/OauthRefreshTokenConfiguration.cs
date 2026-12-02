using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class OauthRefreshTokenConfiguration : IEntityTypeConfiguration<OauthRefreshToken>
{
    public void Configure(EntityTypeBuilder<OauthRefreshToken> builder)
    {
        builder.ToTable("oauth_refresh_tokens");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasMaxLength(100)
            .ValueGeneratedNever();

        builder.Property(x => x.AccessTokenId)
            .HasColumnName("access_token_id")
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(x => x.AccessTokenId);

        builder.Property(x => x.Revoked)
            .HasColumnName("revoked")
            .IsRequired();

        builder.Property(x => x.ExpiresAt)
            .HasColumnName("expires_at");
    }
}