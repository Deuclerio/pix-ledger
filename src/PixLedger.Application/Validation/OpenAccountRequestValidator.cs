using FluentValidation;
using PixLedger.Application.Contracts;

namespace PixLedger.Application.Validation;

public sealed class OpenAccountRequestValidator : AbstractValidator<OpenAccountRequest>
{
    public OpenAccountRequestValidator()
    {
        RuleFor(x => x.HolderName).NotEmpty().MinimumLength(3).MaximumLength(120);
        RuleFor(x => x.Document).NotEmpty();
        RuleFor(x => x.InitialBalance).GreaterThanOrEqualTo(0);
    }
}
