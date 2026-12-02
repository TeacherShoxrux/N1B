namespace N1B.Data.Entities;

public class Review
{
    public long Id { get; set; }
    public long ProductId { get; set; }
    public long UserId { get; set; }
    public string? Comment { get; set; }
    public string? Attachment { get; set; }
    public int Rating { get; set; } = 0;
    public bool IsActive { get; set; } = true;
    public long? OrderId { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}