namespace N1B.Data.Entities;

public class OrderDetail
{
    public long Id { get; set; }
    public long? ProductId { get; set; }
    public long? OrderId { get; set; }
    public decimal Price { get; set; }
    public string? ProductDetails { get; set; }
    public string? Variation { get; set; }
    public decimal? DiscountOnProduct { get; set; }
    public string DiscountType { get; set; } = "amount";
    public int Quantity { get; set; } = 1;
    public decimal TaxAmount { get; set; }
    public string? Variant { get; set; }
    public string Unit { get; set; } = "pc";
    public bool IsStockDecreased { get; set; } = true;
    public long? TimeSlotId { get; set; }
    public DateOnly? DeliveryDate { get; set; }
    public string VatStatus { get; set; } = "excluded"; // included/excluded
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}