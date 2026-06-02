namespace FinanceCalculator.Application.Models;

public sealed record AmortizationMonth(
    int Month,
    decimal Payment,
    decimal Principal,
    decimal Interest,
    decimal Balance);
