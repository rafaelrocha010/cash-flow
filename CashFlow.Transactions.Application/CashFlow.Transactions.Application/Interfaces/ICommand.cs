using MediatR;

namespace CashFlow.Transactions.Application.Interfaces;

public interface ICommand<out TResponse> : IRequest<TResponse>
{
}
