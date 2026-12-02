namespace N1B.Data.Entities;

public class EmailVerification
{
    public long Id { get; set; }
    public string? Email { get; set; }
    public string? Token { get; set; }
    public short OtpHitCount { get; set; } = 0;
    public bool IsTempBlocked { get; set; } = false;
    public DateTime? TempBlockTime { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}