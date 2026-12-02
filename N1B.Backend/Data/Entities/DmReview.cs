namespace N1B.Data.Entities;

public class DmReview
{
    public long Id { get; set; }
    public long DeliveryManId { get; set; }
    public long UserId { get; set; }
    public long OrderId { get; set; }
    public string? Comment { get; set; }
    public string? Attachment { get; set; }
    public int Rating { get; set; } = 0;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}