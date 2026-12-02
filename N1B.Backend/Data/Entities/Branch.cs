namespace N1B.Data.Entities;

public class Branch
{
    public long Id { get; set; }
    public long? RestaurantId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Password { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public string? Address { get; set; }
    public bool Status { get; set; } = true;
    public int Coverage { get; set; } = 1;
    public string? RememberToken { get; set; }
    public string? Image { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}