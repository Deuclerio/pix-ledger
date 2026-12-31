using FluentValidation;
using PixLedger.Application.Contracts;

namespace PixLedger.Application.Validation;

public sealed class TransferPixRequestValidator : AbstractValidator<TransferPixRequest>
{
    public TransferPixRequestValidator()
    {
        RuleFor(x => x.SourceAccountId).NotEmpty();
        RuleFor(x => x.DestinationKey).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}
