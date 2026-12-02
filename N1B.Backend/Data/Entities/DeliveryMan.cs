namespace N1B.Data.Entities;

public class DeliveryMan
{
    public long Id { get; set; }
    public string? FName { get; set; }
    public string? LName { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? IdentityNumber { get; set; }
    public string? IdentityType { get; set; }
    public string? IdentityImage { get; set; }
    public string? Image { get; set; }
    public bool IsActive { get; set; } = true;
    public string Password { get; set; } = string.Empty;
    public string? AuthToken { get; set; }
    public string? FcmToken { get; set; }
    public long BranchId { get; set; } = 1;
    public string ApplicationStatus { get; set; } = "approved"; // pending, approved, denied
    public short LoginHitCount { get; set; } = 0;
    public bool IsTempBlocked { get; set; } = false;
    public DateTime? TempBlockTime { get; set; }
    public string LanguageCode { get; set; } = "en";
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}