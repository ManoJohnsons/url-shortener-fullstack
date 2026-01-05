using EncurtadorUrl.Models;
using EncurtadorUrl.Services;
using Microsoft.AspNetCore.Mvc; // Necessário para [FromServices]
using FluentValidation;

namespace EncurtadorUrl.Endpoints;

public static class UrlEndpoints
{
    public static void MapUrlEndpoints(this WebApplication app)
    {
        app.MapPost("/encurtar", async (
            [FromBody] ShortenRequest request,
            [FromServices] IUrlShortenerService service,
            [FromServices] IValidator<ShortenRequest> validator,
            HttpContext httpContext) =>
        {
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var code = await service.ShortenUrlAsync(request.Url);

            var resultUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/{code}";
            return Results.Ok(new { ShortUrl = resultUrl });
        })
        .WithName("ShortenUrl")
        .RequireRateLimiting("fixed");

        app.MapGet("/{code}", async (
            string code,
            [FromServices] IUrlShortenerService service) =>
        {
            var longUrl = await service.GetOriginalUrlAsync(code);

            if (longUrl == null)
                return Results.NotFound("URL encurtada não encontrada.");

            return Results.Redirect(longUrl);
        })
        .WithName("RedirectUrl");

        app.MapGet("/stats/{code}", async (
            string code,
            [FromServices] IUrlShortenerService service) =>
        {
            var count = await service.GetUrlStatsAsync(code);

            if (count == -1)
                return Results.NotFound("URL não encontrada.");

            return Results.Ok(new
            {
                ShortCode = code,
                TotalClicks = count
            });
        })
        .WithName("GetUrlStats");
    }
}