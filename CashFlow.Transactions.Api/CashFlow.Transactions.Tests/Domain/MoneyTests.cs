using FluentAssertions;
using Xunit;

namespace CashFlow.Transactions.Tests.Domain;

// ⚠️ Ajuste o namespace/classe se o seu VO tiver outro nome
// Ex.: CashFlow.Transactions.Domain.ValueObjects.Money
using CashFlow.Transactions.Domain.ValueObjects;

public sealed class MoneyTests
{
    [Fact]
    public void Create_ShouldThrow_WhenCurrencyIsEmpty()
    {
        var act = () => new Money(10m, "");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_ShouldThrow_WhenAmountIsNegative_IfYourRuleDisallows()
    {
        // Se o seu Money permite negativo, remova este teste.
        var act = () => new Money(-1m, "BRL");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_ShouldCreate_WhenValid()
    {
        var money = new Money(10.50m, "BRL");

        money.Amount.Should().Be(10.50m);
        money.Currency.Should().Be("BRL");
    }
}
