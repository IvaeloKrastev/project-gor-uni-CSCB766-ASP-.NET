namespace FinanceCalculator.Application.Models;

public sealed record RefinancingCalculationInput(
    decimal CurrentBalance,
    decimal CurrentAnnualInterestRate,
    int RemainingMonths,
    decimal NewAnnualInterestRate,
    int NewTermMonths,
    decimal ClosingCosts = 0,
    decimal PrepaymentPenalty = 0);
