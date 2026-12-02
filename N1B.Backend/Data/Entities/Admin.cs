namespace GroFresh.WebApi.Data.Entities;

public class Admin
{
    public long Id { get; set; }
    public string? FName { get; set; }
    public string? LName { get; set; }
    public string? Phone { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? IdentityImage { get; set; }
    public string? IdentityType { get; set; }
    public string? IdentityNumber { get; set; }
    public string? Image { get; set; }
    public string Password { get; set; } = string.Empty;
    public string? RememberToken { get; set; }
    public string? FcmToken { get; set; }
    public bool Status { get; set; } = true;
    public long AdminRoleId { get; set; } = 2;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}