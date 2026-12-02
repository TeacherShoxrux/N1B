namespace N1B.Data.Entities;

public class SearchedData
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long? CategoryId { get; set; }
    public string? Attribute { get; set; }
    public long? AttributeId { get; set; }
    public int ResponseDataCount { get; set; } = 0;
    public int Volume { get; set; } = 0;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}