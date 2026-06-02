namespace FinanceCalculator.Api.Contracts.Responses;

public sealed record RefinancingCalculationResponse(
    decimal CurrentMonthlyPayment,
    decimal NewMonthlyPayment,
    decimal MonthlySavings,
    decimal TotalCurrentCost,
    decimal TotalNewCost,
    decimal NetSavings,
    int? BreakEvenMonths);
