using FluentValidation;
using PixLedger.Application.Contracts;

namespace PixLedger.Application.Validation;

public sealed class RegisterPixKeyRequestValidator : AbstractValidator<RegisterPixKeyRequest>
{
    public RegisterPixKeyRequestValidator()
    {
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Value).NotEmpty().MaximumLength(140);
    }
}
