using AutoMapper;
using CashFlow.Transactions.Application.DTOs;
using CashFlow.Transactions.Domain.Entities;
using CashFlow.Transactions.Domain.Interfaces;
using CashFlow.Transactions.Domain.ValueObjects;
using MediatR;

namespace CashFlow.Transactions.Application.Commands.RecordTransaction;

public sealed class RecordTransactionCommandHandler
    : IRequestHandler<RecordTransactionCommand, TransactionResponseDto>
{
    private readonly ITransactionRepository _repository;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public RecordTransactionCommandHandler(
        ITransactionRepository repository,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repository = repository;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<TransactionResponseDto> Handle(
        RecordTransactionCommand request,
        CancellationToken cancellationToken)
    {
        var money = new Money(request.Amount, request.Currency);
        var category = new TransactionCategory(request.CategoryCode, request.CategoryName);
        var type = (TransactionType)request.Type; // request.Type é int (0/1)

        var transaction = Transaction.Create(
            request.Date,
            money,
            type,
            request.Description,
            category);

        await _repository.AddAsync(transaction, cancellationToken);
        await _uow.CommitAsync(cancellationToken);

        return _mapper.Map<TransactionResponseDto>(transaction);
    }
}
