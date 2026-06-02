using FinanceCalculator.Application.Models;
using FinanceCalculator.Application.Services;

namespace FinanceCalculator.Tests;

public sealed class LeaseCalculatorServiceTests
{
    private readonly LeaseCalculatorService _service = new();

    [Fact]
    public void Calculate_UsesDepreciationPlusFinanceCharge()
    {
        var result = _service.Calculate(new LeaseCalculationInput(
            AssetPrice: 30_000m,
            DownPayment: 3_000m,
            ResidualValue: 15_000m,
            AnnualInterestRate: 6m,
            TermMonths: 36,
            AcquisitionFee: 600m));

        Assert.Equal(27_600m, result.AmountFinanced);
        Assert.Equal(350m, result.DepreciationCharge);
        Assert.Equal(106.50m, result.FinanceCharge);
        Assert.Equal(456.50m, result.MonthlyPayment);
        Assert.Equal(19_434m, result.TotalLeaseCost);
    }
}
