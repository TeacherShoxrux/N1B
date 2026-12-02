namespace N1B.Data.Entities;

public class OauthRefreshToken
{
    public string Id { get; set; } = string.Empty;
    public string AccessTokenId { get; set; } = string.Empty;
    public bool Revoked { get; set; }
    public DateTime? ExpiresAt { get; set; }
}