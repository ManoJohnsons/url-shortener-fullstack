using EncurtadorUrl.Models;

namespace EncurtadorUrl.Data;

public interface IUrlRepository
{
    Task<UrlMapping?> GetByCodeAsync(string code);
    Task AddAsync(UrlMapping mapping);
    Task<bool> CodeExistsAsync(string code);
    Task LogAccessAsync(string code);
    Task<int> GetClickCountAsync(string code);
}