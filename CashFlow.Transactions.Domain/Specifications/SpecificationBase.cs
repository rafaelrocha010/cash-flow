using CashFlow.Transactions.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashFlow.Transactions.Domain.Specifications
{
    public abstract class SpecificationBase<T> : ISpecification<T>
    {
        public virtual string? ErrorMessage { get; protected set; }

        public abstract bool IsSatisfiedBy(T candidate);
    }
}
