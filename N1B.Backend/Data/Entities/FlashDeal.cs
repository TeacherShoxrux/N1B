namespace N1B.Data.Entities;

public class FlashDeal
{
    public long Id { get; set; }
    public string? Title { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? DealType { get; set; }
    public bool Status { get; set; } = false;
    public bool Featured { get; set; } = false;
    public string? Image { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}