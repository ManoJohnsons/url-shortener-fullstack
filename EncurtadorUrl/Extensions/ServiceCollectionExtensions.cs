using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi;

namespace EncurtadorUrl.Extensions;

public static class ServiceCollectionExtensions
{
    // Extensão para Rate Limiter
    public static IServiceCollection AddRateLimitingServices(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // Se passar do limite, retorna erro 429 Too Many Request
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.AddFixedWindowLimiter(policyName: "fixed", options =>
            {
                options.PermitLimit = 5; // Máximo de 5 requisições...
                options.Window = TimeSpan.FromSeconds(10); // ...a cada 10 segundos
                options.QueueLimit = 0; // Não enfileira, rejeita na hora
            });
        });

        return services;
    }

    // Extensão para Swagger
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Encurtador URL API",
                Version = "v1",
                Description = "API de alto desempenho para encurtamento de links."
            });
        });

        return services;
    }
}