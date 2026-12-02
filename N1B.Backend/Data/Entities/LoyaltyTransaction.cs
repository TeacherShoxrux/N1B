namespace N1B.Data.Entities;

public class LoyaltyTransaction
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public string? TransactionId { get; set; }
    public decimal Credit { get; set; } = 0.00m;
    public decimal Debit { get; set; } = 0.00m;
    public decimal Balance { get; set; } = 0.00m;
    public string? TransactionType { get; set; }
    public string? Reference { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}