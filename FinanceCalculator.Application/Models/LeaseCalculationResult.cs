namespace FinanceCalculator.Application.Models;

public sealed record LeaseCalculationResult(
    decimal AmountFinanced,
    decimal DepreciationCharge,
    decimal FinanceCharge,
    decimal MonthlyPayment,
    decimal TotalLeaseCost);
