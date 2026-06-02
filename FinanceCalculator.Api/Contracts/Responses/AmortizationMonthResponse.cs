namespace FinanceCalculator.Api.Contracts.Responses;

public sealed record AmortizationMonthResponse(
    int Month,
    decimal Payment,
    decimal Principal,
    decimal Interest,
    decimal Balance);
