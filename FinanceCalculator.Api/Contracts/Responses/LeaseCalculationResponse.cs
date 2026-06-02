namespace FinanceCalculator.Api.Contracts.Responses;

public sealed record LeaseCalculationResponse(
    decimal AmountFinanced,
    decimal DepreciationCharge,
    decimal FinanceCharge,
    decimal MonthlyPayment,
    decimal TotalLeaseCost);
