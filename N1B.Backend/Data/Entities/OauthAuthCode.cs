namespace N1B.Data.Entities;

public class OauthAuthCode
{
    public string Id { get; set; } = string.Empty;
    public long UserId { get; set; }
    public long ClientId { get; set; }
    public string? Scopes { get; set; }
    public bool Revoked { get; set; }
    public DateTime? ExpiresAt { get; set; }
}