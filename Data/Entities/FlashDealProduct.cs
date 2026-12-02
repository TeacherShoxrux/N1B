namespace N1B.Data.Entities;

public class FlashDealProduct
{
    public long Id { get; set; }
    public long? FlashDealId { get; set; }
    public long? ProductId { get; set; }
    public decimal Discount { get; set; } = 0.00m;
    public string? DiscountType { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}