using FinanceCalculator.Application.Models;
using FinanceCalculator.Application.Services;

namespace FinanceCalculator.Tests;

public sealed class RefinancingCalculatorServiceTests
{
    private readonly RefinancingCalculatorService _service = new(new FinancialMath());

    [Fact]
    public void Calculate_LowerRateShowsSavingsAndBreakEven()
    {
        var result = _service.Calculate(new RefinancingCalculationInput(
            CurrentBalance: 200_000m,
            CurrentAnnualInterestRate: 6m,
            RemainingMonths: 300,
            NewAnnualInterestRate: 4.5m,
            NewTermMonths: 300,
            ClosingCosts: 2_500m,
            PrepaymentPenalty: 500m));

        Assert.True(result.NewMonthlyPayment < result.CurrentMonthlyPayment);
        Assert.True(result.MonthlySavings > 0);
        Assert.Equal(17, result.BreakEvenMonths);
        Assert.True(result.NetSavings > 0);
    }

    [Fact]
    public void Calculate_HigherPaymentDoesNotHaveBreakEvenMonth()
    {
        var result = _service.Calculate(new RefinancingCalculationInput(
            CurrentBalance: 50_000m,
            CurrentAnnualInterestRate: 3m,
            RemainingMonths: 120,
            NewAnnualInterestRate: 8m,
            NewTermMonths: 120,
            ClosingCosts: 1_000m));

        Assert.Null(result.BreakEvenMonths);
        Assert.True(result.MonthlySavings < 0);
    }
}
