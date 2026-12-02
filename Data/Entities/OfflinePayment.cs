namespace N1B.Data.Entities;

public class OfflinePayment
{
    public long Id { get; set; }
    public long OrderId { get; set; }
    public string? PaymentInfo { get; set; }
    public short Status { get; set; } = 0; // 0: pending, 1: approved, 2: denied
    public string? DeniedNote { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}