namespace EncurtadorUrl.Services;

public interface IUrlShortenerService
{
    Task<string> ShortenUrlAsync(string originalUrl);
    Task<string?> GetOriginalUrlAsync(string shortCode);
    Task<int> GetUrlStatsAsync(string shortCode);
}