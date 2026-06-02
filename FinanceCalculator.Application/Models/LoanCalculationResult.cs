namespace FinanceCalculator.Application.Models;

public sealed record LoanCalculationResult(
    decimal MonthlyPayment,
    decimal TotalPayment,
    decimal TotalInterest,
    int PayoffMonths,
    IReadOnlyList<AmortizationMonth> Schedule);
