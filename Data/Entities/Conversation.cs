namespace N1B.Data.Entities;

public class Conversation
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public string? Message { get; set; }
    public string? Reply { get; set; }
    public bool Checked { get; set; } = false;
    public string? Image { get; set; }
    public bool IsReply { get; set; } = false;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}