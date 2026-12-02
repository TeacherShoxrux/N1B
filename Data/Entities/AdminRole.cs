namespace N1B.Data.Entities;

public class AdminRole
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public string? ModuleAccess { get; set; }
    public bool Status { get; set; } = true;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}