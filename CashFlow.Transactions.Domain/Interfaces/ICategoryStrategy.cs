using CashFlow.Transactions.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashFlow.Transactions.Domain.Interfaces
{
    public interface ICategoryStrategy
    {
        string CategoryCode { get; }

        /// <summary>
        /// Determines how this category affects the balance.
        /// For example: Income categories should increase the balance,
        /// Expense categories should decrease it.
        /// </summary>
        Money NormalizeAmount(Money originalAmount, TransactionType type);
    }
}
