using System.ComponentModel.DataAnnotations;

namespace FinanceCalculator.Api.Contracts.Requests;

public sealed class LeaseCalculationRequest
{
    [Range(0.01, 1_000_000_000)]
    public decimal AssetPrice { get; init; }

    [Range(0, 1_000_000_000)]
    public decimal DownPayment { get; init; }

    [Range(0, 1_000_000_000)]
    public decimal ResidualValue { get; init; }

    [Range(0, 100)]
    public decimal AnnualInterestRate { get; init; }

    [Range(1, 600)]
    public int TermMonths { get; init; }

    [Range(0, 1_000_000)]
    public decimal AcquisitionFee { get; init; }
}
