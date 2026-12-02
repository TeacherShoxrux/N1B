namespace N1B.Data.Entities;

public class FailedJob
{
    public long Id { get; set; }
    public string Connection { get; set; } = string.Empty;
    public string Queue { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public string Exception { get; set; } = string.Empty;
    public DateTime FailedAt { get; set; } = DateTime.UtcNow;
}