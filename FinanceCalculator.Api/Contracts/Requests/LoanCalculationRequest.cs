using System.ComponentModel.DataAnnotations;

namespace FinanceCalculator.Api.Contracts.Requests;

public sealed class LoanCalculationRequest
{
    [Range(0.01, 1_000_000_000)]
    public decimal Principal { get; init; }

    [Range(0, 100)]
    public decimal AnnualInterestRate { get; init; }

    [Range(1, 600)]
    public int TermMonths { get; init; }

    [Range(0, 1_000_000)]
    public decimal ExtraMonthlyPayment { get; init; }
}
