namespace N1B.Data.Entities;

public class Message
{
    public long Id { get; set; }
    public long ConversationId { get; set; }
    public long? CustomerId { get; set; }
    public long? DeliverymanId { get; set; }
    public string? Text { get; set; }
    public string? Attachment { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
