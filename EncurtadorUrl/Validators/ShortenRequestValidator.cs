using FluentValidation;
using EncurtadorUrl.Models;

namespace EncurtadorUrl.Validators;

public class ShortenRequestValidator : AbstractValidator<ShortenRequest>
{
    public ShortenRequestValidator()
    {
        RuleFor(x => x.Url)
            .NotEmpty().WithMessage("A URL não pode estar vazia.")
            .Must(BeAValidUrl).WithMessage("A URL fornecida é inválida. Certifique-se de incluir http:// ou https://");
    }

    private bool BeAValidUrl(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out _);
    }
}