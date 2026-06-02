namespace FinanceCalculator.Api.Contracts.Responses;

public sealed record LoanCalculationResponse(
    decimal MonthlyPayment,
    decimal TotalPayment,
    decimal TotalInterest,
    int PayoffMonths,
    IReadOnlyList<AmortizationMonthResponse> Schedule);
