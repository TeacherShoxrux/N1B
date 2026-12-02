namespace N1B.Data.Entities;

public class OrderChangeAmount
{
    public long Id { get; set; }
    public long OrderId { get; set; }
    public decimal OrderAmount { get; set; } = 0.00m;
    public decimal PaidAmount { get; set; } = 0.00m;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}