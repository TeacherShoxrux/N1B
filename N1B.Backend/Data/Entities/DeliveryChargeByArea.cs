namespace N1B.Data.Entities;

public class DeliveryChargeByArea
{
    public long Id { get; set; }
    public int BranchId { get; set; }
    public string AreaName { get; set; } = string.Empty;
    public decimal DeliveryCharge { get; set; } = 0m;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}