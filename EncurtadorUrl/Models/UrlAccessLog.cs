namespace EncurtadorUrl.Models;

public class UrlAccessLog
{
    public Guid Id { get; set; }

    public string ShortCode { get; set; } = string.Empty;
    public DateTime AccessedAt { get; set; }
}