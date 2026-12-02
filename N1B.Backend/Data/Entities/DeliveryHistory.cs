namespace N1B.Data.Entities;

public class DeliveryHistory
{
    public long Id { get; set; }
    public long? OrderId { get; set; }
    public long? DeliverymanId { get; set; }
    public DateTime? Time { get; set; }
    public string? Longitude { get; set; }
    public string? Latitude { get; set; }
    public string? Location { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}