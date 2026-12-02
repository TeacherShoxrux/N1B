namespace N1B.Data.Entities;

public class DeliveryChargeSetup
{
    public long Id { get; set; }
    public int BranchId { get; set; }
    public string DeliveryChargeType { get; set; } = "distance"; // area / distance / fixed
    public decimal DeliveryChargePerKilometer { get; set; } = 0m;
    public decimal MinimumDeliveryCharge { get; set; } = 0m;
    public double MinimumDistanceForFreeDelivery { get; set; } = 0;
    public decimal FixedDeliveryCharge { get; set; } = 0m;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}