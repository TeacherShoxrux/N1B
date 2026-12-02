namespace N1B.Data.Entities;

public class User
{
    public long Id { get; set; }
    public string? FName { get; set; }
    public string? LName { get; set; }
    public string? Email { get; set; }
    public string? Image { get; set; }
    public bool IsPhoneVerified { get; set; } = false;
    public DateTime? EmailVerifiedAt { get; set; }
    public string Password { get; set; } = string.Empty;
    public string? RememberToken { get; set; }
    public string? EmailVerificationToken { get; set; }
    public string? Phone { get; set; }
    public bool IsBlock { get; set; } = false;
    public string? CmFirebaseToken { get; set; }
    public string? TemporaryToken { get; set; }
    public string LoginMedium { get; set; } = "general";
    public decimal LoyaltyPoint { get; set; } = 0.00m;
    public decimal WalletBalance { get; set; } = 0.00m;
    public string? ReferralCode { get; set; }
    public string? ReferredBy { get; set; }
    public short LoginHitCount { get; set; } = 0;
    public bool IsTempBlocked { get; set; } = false;
    public DateTime? TempBlockTime { get; set; }
    public string LanguageCode { get; set; } = "uz";
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}