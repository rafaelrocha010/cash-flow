using CashFlow.Transactions.Domain.Interfaces;
using CashFlow.Transactions.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashFlow.Transactions.Domain.Strategies
{
    public static class CategoryStrategyRegistry
    {
        private static readonly IReadOnlyDictionary<string, ICategoryStrategy> _strategies;

        static CategoryStrategyRegistry()
        {
            var list = new List<ICategoryStrategy>
        {
            new IncomeCategoryStrategy(),
            new ExpenseCategoryStrategy(),
            new TransferCategoryStrategy()
        };

            _strategies = list.ToDictionary(
                s => s.CategoryCode.ToUpperInvariant(),
                s => s);
        }

        public static ICategoryStrategy Resolve(TransactionCategory category)
        {
            if (_strategies.TryGetValue(category.Code.ToUpperInvariant(), out var strategy))
                return strategy;

            // Default rule: treat unknown category as expense or income?
            // Here we choose expense as conservative behavior:
            return new ExpenseCategoryStrategy(category.Code);
        }
    }
}
