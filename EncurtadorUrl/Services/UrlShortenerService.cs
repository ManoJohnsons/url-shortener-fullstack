using EncurtadorUrl.Data;
using EncurtadorUrl.Models;
using StackExchange.Redis;

namespace EncurtadorUrl.Services;

public class UrlShortenerService(IUrlRepository repository, IConnectionMultiplexer redis) : IUrlShortenerService
{
    private readonly IUrlRepository _repository = repository;
    private readonly IConnectionMultiplexer _redis = redis;
    private const int ShortCodeLength = 6;
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
    private const int CacheDurationInDays = 7;

    public async Task<string> ShortenUrlAsync(string originalUrl)
    {
        var code = await GenerateUniqueCodeAsync();

        // Cria o objeto de mapeamento
        var mapping = new UrlMapping
        {
            Id = Guid.NewGuid(),
            LongUrl = originalUrl,
            ShortCode = code,
            CreatedAt = DateTime.UtcNow // Usar sempre UTC no banco
        };

        // Salvar no PostgreSQL (Fonte da verdade)
        await _repository.AddAsync(mapping);

        // Salvar no Redis (Cache)
        // Vou guardar por 7 dias no cache. Se ninguém acessar em 7 dias, sai da memória.
        var dbRedis = _redis.GetDatabase();
        await dbRedis.StringSetAsync(code, mapping.LongUrl, TimeSpan.FromDays(CacheDurationInDays));

        return code;
    }

    public async Task<string?> GetOriginalUrlAsync(string shortCode)
    {
        var dbRedis = _redis.GetDatabase();

        // Tenta pegar do Redis (MUITO RÁPIDO)
        string? cachedUrl = await dbRedis.StringGetAsync(shortCode);

        // Se achou no cache (Cache Hit)
        if (!string.IsNullOrEmpty(cachedUrl))
        {
            await _repository.LogAccessAsync(shortCode);
            return cachedUrl;
        }

        // Se não achou, vai no Banco de Dados (Cache Miss)
        // Busca a URL original baseada no código curto
        var mapping = await _repository.GetByCodeAsync(shortCode);

        if (mapping == null) return null;

        // "Hidrata" o cache (Salva no Redis para a próxima vez ser rápida)
        await dbRedis.StringSetAsync(shortCode, mapping.LongUrl, TimeSpan.FromDays(CacheDurationInDays));
        await _repository.LogAccessAsync(shortCode);

        return mapping.LongUrl;
    }

    // Método privado para encapsular a lógica de geração
    private async Task<string> GenerateUniqueCodeAsync()
    {
        var random = new Random();

        // Prevenção de Colisão com geração do código
        while (true)
        {
            var code = new string([.. Enumerable.Repeat(Alphabet, ShortCodeLength).Select(s => s[random.Next(s.Length)])]);

            // Verifica se o código gerado já existe no banco
            if (!await _repository.CodeExistsAsync(code))
                return code; // Se NÃO existe, podemos usar esse código. Quebra o loop retornando o código gerado.

            // Se existe, o loop roda de novo e gera outro código.
        }
    }

    public async Task<int> GetUrlStatsAsync(string shortCode)
    {
        if (!await _repository.CodeExistsAsync(shortCode))
            return -1; // Código de erro simples para "Não encontrado"

        return await _repository.GetClickCountAsync(shortCode);
    }
}