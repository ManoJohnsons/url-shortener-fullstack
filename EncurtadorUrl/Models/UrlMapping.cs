using Microsoft.EntityFrameworkCore;

namespace EncurtadorUrl.Models;

[Index(nameof(ShortCode), IsUnique = true)]
public class UrlMapping
{
    public Guid Id { get; set; }
    public string LongUrl { get; set; } = string.Empty;
    public string ShortCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}