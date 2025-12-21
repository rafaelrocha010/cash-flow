using FluentValidation;

namespace CashFlow.Transactions.Application.Commands.RecordTransaction;

public sealed class RecordTransactionCommandValidator : AbstractValidator<RecordTransactionCommand>
{
    public RecordTransactionCommandValidator()
    {
        RuleFor(x => x.Date)
            .NotEmpty();

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(400);

        RuleFor(x => x.Amount)
            .GreaterThan(0);

        RuleFor(x => x.Currency)
            .NotEmpty()
            .Length(3);

        RuleFor(x => x.CategoryCode)
            .NotEmpty()
            .MaximumLength(64);

        RuleFor(x => x.Type)
            .Must(t => t == 0 || t == 1)
            .WithMessage("Type must be 0 (Debit) or 1 (Credit).");
    }
}
