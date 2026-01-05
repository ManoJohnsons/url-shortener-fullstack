using EncurtadorUrl.Data;
using EncurtadorUrl.Endpoints;
using EncurtadorUrl.Extensions;
using EncurtadorUrl.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// --- CONFIGURAÇÃO DOS SERVIÇOS ---
// Aqui se configura o Banco de Dados, Swagger, etc.

// --- SWAGGER ---
builder.Services.AddSwaggerDocumentation();

// --- POSTGRESQL ---
var pgConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não encontrada.");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(pgConnectionString));
// Registro do Repositório
builder.Services.AddScoped<IUrlRepository, UrlRepository>();

// --- REDIS (SINGLETON) ---
// O ConnectionMultiplexer é caro para criar, por isso criamos uma única vez e depois o reutilizamos.
var redisConnectionString = builder.Configuration.GetConnectionString("RedisConnection")
    ?? throw new InvalidOperationException("Connection string 'RedisConnection' não encontrada.");
builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnectionString));

// --- RATE LIMITER ---
builder.Services.AddRateLimitingServices();

// --- VALIDATORS ---
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// --- SERVIÇOS DO APP ---
builder.Services.AddScoped<IUrlShortenerService, UrlShortenerService>();

// Configura CORS para permitir requisições de qualquer origem
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Middleware de erro
app.UseMiddleware<EncurtadorUrl.Middleware.GlobalExceptionMiddleware>();

// Ativa o Rate Limiter
app.UseRateLimiter();

// Configura o pipeline de requisição HTTP.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors();

// --- MAPEAMENTO DE ROTAS ---
app.MapUrlEndpoints();

app.Run();