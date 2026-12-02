namespace N1B.Data.Entities;

public class OrderImage
{
    public long Id { get; set; }
    public long OrderId { get; set; }
    public string? Image { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}