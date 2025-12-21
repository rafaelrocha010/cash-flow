using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashFlow.Transactions.Domain.Interfaces
{
    public interface ISpecification<in T>
    {
        bool IsSatisfiedBy(T candidate);
        string? ErrorMessage { get; }
    }
}
