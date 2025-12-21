using CashFlow.Transactions.Domain.Events;
using CashFlow.Transactions.Tests.Shared;
using FluentAssertions;
using Xunit;

namespace CashFlow.Transactions.Tests.Domain;

public sealed class TransactionDomainEventTests
{
    [Fact]
    public void Create_ShouldAdd_TransactionRecordedDomainEvent()
    {
        var tx = TransactionTestBuilder.CreateDefault();

        tx.DomainEvents.Should().ContainSingle(e => e is TransactionRecordedDomainEvent);
    }
}
