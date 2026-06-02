namespace FinanceCalculator.Application.Models;

public sealed record RefinancingCalculationResult(
    decimal CurrentMonthlyPayment,
    decimal NewMonthlyPayment,
    decimal MonthlySavings,
    decimal TotalCurrentCost,
    decimal TotalNewCost,
    decimal NetSavings,
    int? BreakEvenMonths);
