using EncurtadorUrl.Models;
using Microsoft.EntityFrameworkCore;

namespace EncurtadorUrl.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // Representa a tabela de UrlMappings no banco
    public DbSet<UrlMapping> UrlMappings { get; set; }

    // Representa a tabela de UrlAccessLogs no banco
    public DbSet<UrlAccessLog> UrlAccessLogs { get; set; }
}