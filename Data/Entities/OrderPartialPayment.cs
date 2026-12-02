namespace N1B.Data.Entities;

public class OrderPartialPayment
{
    public long Id { get; set; }
    public long OrderId { get; set; }
    public string PaidWith { get; set; } = string.Empty;
    public decimal PaidAmount { get; set; } = 0.00m;
    public decimal DueAmount { get; set; } = 0.00m;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}