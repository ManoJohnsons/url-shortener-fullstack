using EncurtadorUrl.Models;
using Microsoft.EntityFrameworkCore;

namespace EncurtadorUrl.Data;

public class UrlRepository(AppDbContext context) : IUrlRepository
{
    private readonly AppDbContext _context = context;

    public async Task AddAsync(UrlMapping mapping)
    {
        _context.UrlMappings.Add(mapping);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> CodeExistsAsync(string code)
    {
        return await _context.UrlMappings.AnyAsync(m => m.ShortCode == code);
    }

    public async Task<UrlMapping?> GetByCodeAsync(string code)
    {
        return await _context.UrlMappings
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.ShortCode == code);
    }

    public async Task<int> GetClickCountAsync(string code)
    {
        return await _context.UrlAccessLogs
            .CountAsync(l => l.ShortCode == code);
    }

    public async Task LogAccessAsync(string code)
    {
        var log = new UrlAccessLog
        {
            Id = Guid.NewGuid(),
            ShortCode = code,
            AccessedAt = DateTime.UtcNow
        };

        _context.UrlAccessLogs.Add(log);

        await _context.SaveChangesAsync();
    }
}