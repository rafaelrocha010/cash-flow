using CashFlow.Transactions.Domain.Interfaces;
using CashFlow.Transactions.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashFlow.Transactions.Domain.Strategies
{
    public sealed class IncomeCategoryStrategy : ICategoryStrategy
    {
        public string CategoryCode { get; }

        public IncomeCategoryStrategy(string categoryCode = "INCOME_GENERAL")
        {
            CategoryCode = categoryCode;
        }

        public Money NormalizeAmount(Money originalAmount, TransactionType type)
        {
            // For income, normalized amount should be positive.
            var amount = originalAmount.IsNegative ? originalAmount.Negate() : originalAmount;
            return new Money(amount.Amount, amount.Currency);
        }
    }
}

