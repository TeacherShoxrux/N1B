namespace N1B.Data.Entities;

public class Translation
{
    public long Id { get; set; }
    public string TranslationableType { get; set; } = string.Empty;
    public long TranslationableId { get; set; }
    public string Locale { get; set; } = string.Empty;
    public string? Key { get; set; }
    public string? Value { get; set; }
}