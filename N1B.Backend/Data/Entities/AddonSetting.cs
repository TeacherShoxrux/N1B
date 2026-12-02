namespace GroFresh.Domain.Entities;

public class AddonSetting
{
    public Guid Id { get; set; }
    public string? KeyName { get; set; }
    public string? LiveValues { get; set; }
    public string? TestValues { get; set; }
    public string? SettingsType { get; set; }
    public string Mode { get; set; } = "live";
    public bool IsActive { get; set; } = true;
    public string? AdditionalData { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}