namespace N1B.Data.Entities;

public class Tag
{
    public long Id { get; set; }
    public string TagName { get; set; } = string.Empty;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}