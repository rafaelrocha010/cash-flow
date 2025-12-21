using MediatR;

namespace CashFlow.Transactions.Application.Interfaces;

public interface ICommandHandler<in TCommand, TResponse>
    : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
}
