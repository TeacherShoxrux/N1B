namespace N1B.Data.Entities;

public class TimeSlot
{
    public long Id { get; set; }
    public TimeOnly? StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
    public bool Status { get; set; } = true;
    public DateOnly? Date { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}