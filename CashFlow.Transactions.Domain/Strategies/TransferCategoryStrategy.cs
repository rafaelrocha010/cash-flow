using CashFlow.Transactions.Domain.Interfaces;
using CashFlow.Transactions.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashFlow.Transactions.Domain.Strategies
{
    public sealed class TransferCategoryStrategy : ICategoryStrategy
    {
        public string CategoryCode { get; }

        public TransferCategoryStrategy(string categoryCode = "TRANSFER")
        {
            CategoryCode = categoryCode;
        }

        public Money NormalizeAmount(Money originalAmount, TransactionType type)
        {
            // For internal transfers, net effect on global balance may be zero.
            // But we keep the sign consistent.
            return originalAmount;
        }
    }
}
