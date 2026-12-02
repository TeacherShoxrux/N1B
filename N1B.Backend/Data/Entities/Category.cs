namespace N1B.Data.Entities;

public class Category
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public long ParentId { get; set; }
    public int Position { get; set; }
    public bool Status { get; set; } = true;
    public string Image { get; set; } = "def.png";
    public short Priority { get; set; } = 1;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}