using System.ComponentModel.DataAnnotations;

namespace FinanceCalculator.Api.Contracts.Requests;

public sealed class RefinancingCalculationRequest
{
    [Range(0.01, 1_000_000_000)]
    public decimal CurrentBalance { get; init; }

    [Range(0, 100)]
    public decimal CurrentAnnualInterestRate { get; init; }

    [Range(1, 600)]
    public int RemainingMonths { get; init; }

    [Range(0, 100)]
    public decimal NewAnnualInterestRate { get; init; }

    [Range(1, 600)]
    public int NewTermMonths { get; init; }

    [Range(0, 1_000_000)]
    public decimal ClosingCosts { get; init; }

    [Range(0, 1_000_000)]
    public decimal PrepaymentPenalty { get; init; }
}
