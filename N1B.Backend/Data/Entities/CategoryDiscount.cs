namespace N1B.Data.Entities;

public class CategoryDiscount
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public int CategoryId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? ExpireDate { get; set; }
    public string? DiscountType { get; set; }
    public decimal DiscountAmount { get; set; } = 0.00m;
    public decimal MaximumAmount { get; set; } = 0.00m;
    public bool Status { get; set; } = false;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}