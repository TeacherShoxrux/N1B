namespace N1B.Data.Entities;

public class Banner
{
    public long Id { get; set; }
    public string? Title { get; set; }
    public string? Image { get; set; }
    public long? ProductId { get; set; }
    public long? CategoryId { get; set; }
    public bool Status { get; set; } = true;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}