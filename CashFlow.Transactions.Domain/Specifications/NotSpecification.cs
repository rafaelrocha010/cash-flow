using CashFlow.Transactions.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashFlow.Transactions.Domain.Specifications
{
    public sealed class NotSpecification<T> : SpecificationBase<T>
    {
        private readonly ISpecification<T> _inner;

        public NotSpecification(ISpecification<T> inner, string? errorMessage = null)
        {
            _inner = inner;
            ErrorMessage = errorMessage;
        }

        public override bool IsSatisfiedBy(T candidate)
            => !_inner.IsSatisfiedBy(candidate);
    }
}
