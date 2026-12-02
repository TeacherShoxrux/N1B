namespace N1B.Data.Entities;

public class Newsletter
{
    public long Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}