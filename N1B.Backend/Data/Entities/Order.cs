namespace N1B.Data.Entities;

public class Order
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public bool IsGuest { get; set; } = false;
    public decimal OrderAmount { get; set; }
    public decimal CouponDiscountAmount { get; set; }
    public string? CouponDiscountTitle { get; set; }
    public string PaymentStatus { get; set; } = "unpaid";
    public string OrderStatus { get; set; } = "pending";
    public decimal TotalTaxAmount { get; set; }
    public string? PaymentMethod { get; set; }
    public string? TransactionReference { get; set; }
    public long? DeliveryAddressId { get; set; }
    public bool Checked { get; set; } = false;
    public long? DeliveryManId { get; set; }
    public decimal DeliveryCharge { get; set; }
    public string? OrderNote { get; set; }
    public string? CouponCode { get; set; }
    public string OrderType { get; set; } = "delivery";
    public long BranchId { get; set; } = 1;
    public long? TimeSlotId { get; set; }
    public DateOnly? Date { get; set; }
    public DateOnly? DeliveryDate { get; set; }
    public string? Callback { get; set; }
    public decimal ExtraDiscount { get; set; }
    public string? DeliveryAddress { get; set; }
    public string? PaymentBy { get; set; }
    public string? PaymentNote { get; set; }
    public decimal FreeDeliveryAmount { get; set; }
    public decimal WeightChargeAmount { get; set; }
    public decimal BringChangeAmount { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}