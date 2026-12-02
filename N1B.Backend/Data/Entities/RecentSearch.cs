namespace N1B.Data.Entities;

public class RecentSearch
{
    public long Id { get; set; }
    public string? Keyword { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}