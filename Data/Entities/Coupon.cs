namespace N1B.Data.Entities;

public class Coupon
{
    public long Id { get; set; }
    public string? Title { get; set; }
    public string? Code { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? ExpireDate { get; set; }
    public decimal MinPurchase { get; set; } = 0.00m;
    public decimal MaxDiscount { get; set; } = 0.00m;
    public decimal Discount { get; set; } = 0.00m;
    public string DiscountType { get; set; } = "percentage";
    public bool Status { get; set; } = true;
    public string CouponType { get; set; } = "default";
    public int? Limit { get; set; }
    public int? CustomerId { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}