using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CashFlow.Transactions.Domain.Entities;

namespace CashFlow.Transactions.Domain.Specifications
{
    public sealed class TransactionDescriptionRequiredSpecification : SpecificationBase<Transaction>
    {
        public TransactionDescriptionRequiredSpecification()
        {
            ErrorMessage = "Transaction description is required.";
        }

        public override bool IsSatisfiedBy(Transaction candidate)
            => !string.IsNullOrWhiteSpace(candidate.Description);
    }
}
