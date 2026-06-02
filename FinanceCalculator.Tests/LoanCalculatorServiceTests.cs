using FinanceCalculator.Application.Models;
using FinanceCalculator.Application.Services;

namespace FinanceCalculator.Tests;

public sealed class LoanCalculatorServiceTests
{
    private readonly LoanCalculatorService _service = new(new FinancialMath());

    [Fact]
    public void Calculate_BuildsAmortizationSchedule()
    {
        var result = _service.Calculate(new LoanCalculationInput(
            Principal: 100_000m,
            AnnualInterestRate: 6m,
            TermMonths: 360));

        Assert.Equal(599.55m, result.MonthlyPayment);
        Assert.Equal(360, result.PayoffMonths);
        Assert.Equal(360, result.Schedule.Count);
        Assert.Equal(0m, result.Schedule[^1].Balance);
        Assert.InRange(result.TotalInterest, 115_000m, 116_500m);
    }

    [Fact]
    public void Calculate_ExtraPayment_ReducesPayoffTimeAndInterest()
    {
        var regular = _service.Calculate(new LoanCalculationInput(80_000m, 5.5m, 240));
        var accelerated = _service.Calculate(new LoanCalculationInput(80_000m, 5.5m, 240, 150m));

        Assert.True(accelerated.PayoffMonths < regular.PayoffMonths);
        Assert.True(accelerated.TotalInterest < regular.TotalInterest);
    }
}
