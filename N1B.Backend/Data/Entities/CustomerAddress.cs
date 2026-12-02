namespace N1B.Data.Entities;

public class CustomerAddress
{
    public long Id { get; set; }
    public string AddressType { get; set; } = string.Empty;
    public string ContactPersonNumber { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public long? UserId { get; set; }
    public bool IsGuest { get; set; } = false;
    public string? ContactPersonName { get; set; }
    public string? Road { get; set; }
    public string? House { get; set; }
    public string? Floor { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}