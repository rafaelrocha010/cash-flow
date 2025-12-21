using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashFlow.Transactions.Application.DTOs
{
    public sealed class TransactionRequestDto
    {
        public DateTime Date { get; init; }
        public string Description { get; init; } = string.Empty;
        public decimal Amount { get; init; }
        public int Type { get; init; }
        public string CategoryCode { get; init; } = "EXPENSE_GENERAL";
        public string? CategoryName { get; init; }
        public string Currency { get; init; } = "BRL";
    }
}
