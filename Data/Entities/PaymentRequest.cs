namespace N1B.Data.Entities;

public class PaymentRequest
{
    public Guid Id { get; set; }
    public string? PayerId { get; set; }
    public string? ReceiverId { get; set; }
    public decimal PaymentAmount { get; set; } = 0.00m;
    public string? GatewayCallbackUrl { get; set; }
    public string? SuccessHook { get; set; }
    public string? FailureHook { get; set; }
    public string? TransactionId { get; set; }
    public string CurrencyCode { get; set; } = "UZS";
    public string? PaymentMethod { get; set; }
    public string? AdditionalData { get; set; }
    public bool IsPaid { get; set; } = false;
    public string? PayerInformation { get; set; }
    public string? ExternalRedirectLink { get; set; }
    public string? ReceiverInformation { get; set; }
    public string? AttributeId { get; set; }
    public string? Attribute { get; set; }
    public string? PaymentPlatform { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}