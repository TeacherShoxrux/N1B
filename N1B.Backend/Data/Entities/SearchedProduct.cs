namespace N1B.Data.Entities;

public class SearchedProduct
{
    public long Id { get; set; }
    public long? RecentSearchId { get; set; }
    public long? ProductId { get; set; }
    public long? UserId { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}