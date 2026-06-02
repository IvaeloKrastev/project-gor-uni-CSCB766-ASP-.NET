using FinanceCalculator.Application.Services;

namespace FinanceCalculator.Tests;

public sealed class FinancialMathTests
{
    private readonly FinancialMath _math = new();

    [Fact]
    public void CalculateAmortizedPayment_ReturnsStandardMortgagePayment()
    {
        var payment = _math.CalculateAmortizedPayment(100_000m, 6m, 360);

        Assert.Equal(599.55m, payment);
    }

    [Fact]
    public void CalculateAmortizedPayment_HandlesZeroInterest()
    {
        var payment = _math.CalculateAmortizedPayment(12_000m, 0m, 12);

        Assert.Equal(1_000m, payment);
    }
}
