using CashFlow.Transactions.Domain.Entities;
using CashFlow.Transactions.Domain.Interfaces;
using CashFlow.Transactions.Domain.Exceptions;

namespace CashFlow.Transactions.Domain.Specifications
{
    public static class TransactionValidSpecification
    {
        public static void Validate(Transaction transaction)
        {
            var errors = new List<string>();

            var specs = new ISpecification<Transaction>[]
            {
            new TransactionAmountPositiveSpecification(),
            new TransactionDescriptionRequiredSpecification(),
            new TransactionDateSpecification()
            };

            foreach (var spec in specs)
            {
                if (!spec.IsSatisfiedBy(transaction) && !string.IsNullOrWhiteSpace(spec.ErrorMessage))
                    errors.Add(spec.ErrorMessage!);
            }

            if (errors.Count > 0)
                throw new ValidationException(errors);
        }
    }
}
