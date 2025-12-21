using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashFlow.Transactions.Domain.Exceptions
{
    public sealed class ValidationException : DomainException
    {
        public IReadOnlyCollection<string> Errors { get; }

        public ValidationException(IEnumerable<string> errors)
            : base("Domain validation failed.")
        {
            Errors = errors.ToArray();
        }
    }
}
