namespace N1B.Data.Entities;

public class AiSetting
{
    public long Id { get; set; }
    public string AiName { get; set; } = string.Empty;
    public string? BaseUrl { get; set; }
    public string? ApiKey { get; set; }
    public string? OrganizationId { get; set; }
    public bool Status { get; set; } = false;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}