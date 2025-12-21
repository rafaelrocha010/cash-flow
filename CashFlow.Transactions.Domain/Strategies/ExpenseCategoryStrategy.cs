using CashFlow.Transactions.Domain.Interfaces;
using CashFlow.Transactions.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashFlow.Transactions.Domain.Strategies
{
    public sealed class ExpenseCategoryStrategy : ICategoryStrategy
    {
        public string CategoryCode { get; }

        public ExpenseCategoryStrategy(string categoryCode = "EXPENSE_GENERAL")
        {
            CategoryCode = categoryCode;
        }

        public Money NormalizeAmount(Money originalAmount, TransactionType type)
        {
            // For expense, normalized amount should be negative.
            var amount = originalAmount.IsPositive ? originalAmount.Negate() : originalAmount;
            return new Money(amount.Amount, amount.Currency);
        }
    }
}
