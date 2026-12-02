namespace N1B.Data.Entities;

public class WeightSetting
{
    public long Id { get; set; }
    public long BranchId { get; set; }
    public string? Key { get; set; }
    public string? Value { get; set; }
    public string? Type { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}