namespace N1B.Data.Entities;

public class PasswordReset
{
    public string EmailOrPhone { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime? CreatedAt { get; set; }
    public short OtpHitCount { get; set; } = 0;
    public bool IsTempBlocked { get; set; } = false;
    public DateTime? TempBlockTime { get; set; }
}