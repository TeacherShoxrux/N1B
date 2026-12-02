namespace N1B.Data.Entities;

public class OrderArea
{
    public long Id { get; set; }
    public long OrderId { get; set; }
    public long BranchId { get; set; }
    public long AreaId { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}