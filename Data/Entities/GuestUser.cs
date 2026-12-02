namespace N1B.Data.Entities;

public class GuestUser
{
    public long Id { get; set; }
    public string? IpAddress { get; set; }
    public string? FcmToken { get; set; }
    public string LanguageCode { get; set; } = "en";
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}