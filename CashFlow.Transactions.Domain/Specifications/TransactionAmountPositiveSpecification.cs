using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CashFlow.Transactions.Domain.Entities;

namespace CashFlow.Transactions.Domain.Specifications
{
    public sealed class TransactionAmountPositiveSpecification : SpecificationBase<Transaction>
    {
        public TransactionAmountPositiveSpecification()
        {
            ErrorMessage = "Transaction amount must be greater than zero.";
        }

        public override bool IsSatisfiedBy(Transaction candidate)
            => candidate.Amount.IsPositive;
    }
}
