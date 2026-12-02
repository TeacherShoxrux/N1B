namespace N1B.Data.Entities;

public class CategorySearchedByUser
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public long? CategoryId { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}