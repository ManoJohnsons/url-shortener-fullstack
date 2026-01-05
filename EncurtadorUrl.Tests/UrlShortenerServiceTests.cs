using EncurtadorUrl.Data;
using EncurtadorUrl.Models;
using EncurtadorUrl.Services;
using Moq;
using StackExchange.Redis;

namespace EncurtadorUrl.Tests;

public class UrlShortenerServiceTests
{
    private readonly Mock<IUrlRepository> _mockRepo;
    private readonly Mock<IConnectionMultiplexer> _mockRedis;
    private readonly Mock<IDatabase> _mockRedisDb;
    private readonly UrlShortenerService _service;

    public UrlShortenerServiceTests()
    {
        _mockRepo = new Mock<IUrlRepository>();
        _mockRedis = new Mock<IConnectionMultiplexer>();
        _mockRedisDb = new Mock<IDatabase>();

        _mockRedis.Setup(r => r.GetDatabase(It.IsAny<int>(), It.IsAny<object>()))
                .Returns(_mockRedisDb.Object);

        _service = new UrlShortenerService(_mockRepo.Object, _mockRedis.Object);
    }

    [Fact]
    public async Task ShortenUrlAsync_ShouldSaveToRepository_WhenCalled()
    {
        // Arrange (Organizar)
        string originalUrl = "https://www.google.com";

        // Quando perguntarem se o código existe, diga false (evitando a colisão)
        _mockRepo.Setup(r => r.CodeExistsAsync(It.IsAny<string>()))
                .ReturnsAsync(false);

        // Act (Agir)
        var result = await _service.ShortenUrlAsync(originalUrl);

        // Assert (Verificar)
        // Verifica se retornou um código de 6 caracteres
        Assert.Equal(6, result.Length);

        // Verifica se o método AddAsync do repositório foi chamado uma vez
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<UrlMapping>()), Times.Once);

        // Verifica se salvou no Redis também
        // Usa Invocations para verificar que StringSetAsync foi chamado (independente do overload)
        Assert.Contains(_mockRedisDb.Invocations,
            i => i.Method.Name == "StringSetAsync");
    }

    [Fact]
    public async Task GetUrlStatsAsync_ShouldReturnCount_WhenUrlExists()
    {
        // Arrange (Organizar)
        string code = "Abc123";
        int expectedClicks = 42;

        // Simulamos que o código existe
        _mockRepo.Setup(r => r.CodeExistsAsync(code)).ReturnsAsync(true);
        // Simulamos que o banco retorna 42 cliques
        _mockRepo.Setup(r => r.GetClickCountAsync(code)).ReturnsAsync(expectedClicks);

        // Act (Agir)
        var result = await _service.GetUrlStatsAsync(code);

        // Assert (Verificar)
        Assert.Equal(expectedClicks, result);

        // Verifica se o método GetClickCount do repositório foi chamado uma vez com o determinado código
        _mockRepo.Verify(r => r.GetClickCountAsync(code), Times.Once);
    }

    [Fact]
    public async Task GetOriginalUrlAsync_ShouldLogAccess_WhenUrlFound()
    {
        // Arrange (Organizar)
        string code = "Abc123";
        string longUrl = "https://www.microsoft.com";

        // Simula que NÃO está no Redis (cache miss) para forçar ir ao banco
        _mockRedisDb.Setup(r => r.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
                    .ReturnsAsync(RedisValue.Null);

        // Simula que a URL existe no Banco
        _mockRepo.Setup(r => r.GetByCodeAsync(code))
                 .ReturnsAsync(new UrlMapping { LongUrl = longUrl, ShortCode = code });

        // Act (Agir)
        var result = await _service.GetOriginalUrlAsync(code);

        // Assert (Verificar)
        Assert.Equal(longUrl, result);

        // Verifica se o método LogAccess do repositório foi chamado uma vez com o determinado código
        _mockRepo.Verify(r => r.LogAccessAsync(code), Times.Once);
    }
}