namespace N1B.Data.Entities;

public class RegisterDevice
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string UserType { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public string? BrowserName { get; set; }
    public string? BrowserVersion { get; set; }
    public string? DeviceType { get; set; }
    public string? DevicePlatform { get; set; }
    public string IsRobot { get; set; } = "0";
    public string UniqueIdentifier { get; set; } = string.Empty;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}