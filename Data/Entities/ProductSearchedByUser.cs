namespace N1B.Data.Entities;

public class ProductSearchedByUser
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public long? ProductId { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}