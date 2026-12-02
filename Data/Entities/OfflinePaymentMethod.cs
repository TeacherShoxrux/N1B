namespace N1B.Data.Entities;

public class OfflinePaymentMethod
{
    public long Id { get; set; }
    public string MethodName { get; set; } = string.Empty;
    public string MethodFields { get; set; } = string.Empty;
    public string? PaymentNote { get; set; }
    public string MethodInformations { get; set; } = string.Empty;
    public int Status { get; set; } = 1;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}