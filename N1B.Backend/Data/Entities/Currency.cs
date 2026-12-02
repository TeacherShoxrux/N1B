namespace N1B.Data.Entities;

public class Currency
{
    public long Id { get; set; }
    public string? Country { get; set; }
    public string? CurrencyCode { get; set; }
    public string? CurrencySymbol { get; set; }
    public decimal? ExchangeRate { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}