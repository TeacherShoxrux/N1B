namespace N1B.Data.Entities;

public class OauthClient
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Secret { get; set; }
    public string? Provider { get; set; }
    public string Redirect { get; set; } = string.Empty;
    public bool PersonalAccessClient { get; set; }
    public bool PasswordClient { get; set; }
    public bool Revoked { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}