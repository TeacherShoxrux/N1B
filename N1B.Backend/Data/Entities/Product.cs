namespace N1B.Data.Entities;

public class Product
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Image { get; set; }
    public decimal Price { get; set; } = 0.00m;
    public string? Variations { get; set; }
    public decimal Tax { get; set; } = 0.00m;
    public bool Status { get; set; } = true;
    public string? Attributes { get; set; }
    public string? CategoryIds { get; set; }
    public string? ChoiceOptions { get; set; }
    public decimal Discount { get; set; } = 0.00m;
    public string DiscountType { get; set; } = "percent";
    public string TaxType { get; set; } = "percent";
    public string Unit { get; set; } = "pc";
    public long TotalStock { get; set; } = 0;
    public decimal? Capacity { get; set; }
    public bool DailyNeeds { get; set; } = false;
    public int PopularityCount { get; set; } = 0;
    public bool IsFeatured { get; set; } = false;
    public int ViewCount { get; set; } = 0;
    public int MaximumOrderQuantity { get; set; } = 10;
    public decimal Weight { get; set; } = 0.00m;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}