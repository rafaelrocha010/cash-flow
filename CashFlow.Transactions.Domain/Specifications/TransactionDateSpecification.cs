using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CashFlow.Transactions.Domain.Entities;

namespace CashFlow.Transactions.Domain.Specifications
{
    public sealed class TransactionDateSpecification : SpecificationBase<Transaction>
    {
        public TransactionDateSpecification()
        {
            ErrorMessage = "Transaction date cannot be in the future.";
        }

        public override bool IsSatisfiedBy(Transaction candidate)
            => candidate.Date.Date <= DateTime.UtcNow.Date;
    }
}
