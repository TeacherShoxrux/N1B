namespace N1B.Data.Entities;

public class TrackDeliveryman
{
    public long Id { get; set; }
    public long? OrderId { get; set; }
    public long? DeliveryManId { get; set; }
    public string? Longitude { get; set; }
    public string? Latitude { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}