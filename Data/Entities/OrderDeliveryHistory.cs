namespace N1B.Data.Entities;

public class OrderDeliveryHistory
{
    public long Id { get; set; }
    public long? OrderId { get; set; }
    public long? DeliveryManId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string? StartLocation { get; set; }
    public string? EndLocation { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}