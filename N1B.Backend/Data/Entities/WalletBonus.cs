namespace N1B.Data.Entities;

public class WalletBonus
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string BonusType { get; set; } = string.Empty;
    public decimal BonusAmount { get; set; } = 0.00m;
    public decimal MinimumAddAmount { get; set; } = 0.00m;
    public decimal MaximumBonusAmount { get; set; } = 0.00m;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool Status { get; set; } = true;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
