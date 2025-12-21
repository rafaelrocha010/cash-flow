using CashFlow.Transactions.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashFlow.Transactions.Domain.Specifications
{
    public sealed class AndSpecification<T> : SpecificationBase<T>
    {
        private readonly ISpecification<T> _left;
        private readonly ISpecification<T> _right;

        public AndSpecification(ISpecification<T> left, ISpecification<T> right, string? errorMessage = null)
        {
            _left = left;
            _right = right;
            ErrorMessage = errorMessage;
        }

        public override bool IsSatisfiedBy(T candidate)
            => _left.IsSatisfiedBy(candidate) && _right.IsSatisfiedBy(candidate);
    }
}
