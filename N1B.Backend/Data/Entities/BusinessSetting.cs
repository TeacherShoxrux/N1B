namespace N1B.Data.Entities;

public class BusinessSetting
{
    public long Id { get; set; }
    public string? Key { get; set; }
    public string? Value { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}