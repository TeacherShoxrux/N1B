namespace N1B.Data.Entities;

public class SearchedKeywordCount
{
    public long Id { get; set; }
    public long? RecentSearchId { get; set; }
    public int KeywordCount { get; set; } = 0;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}