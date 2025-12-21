using MediatR;

namespace CashFlow.Transactions.Application.Interfaces;

public interface IQuery<out TResponse> : IRequest<TResponse>
{
}
