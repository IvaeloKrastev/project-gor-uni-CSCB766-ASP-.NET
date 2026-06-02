namespace FinanceCalculator.Application.Models;

public sealed record LeaseCalculationInput(
    decimal AssetPrice,
    decimal DownPayment,
    decimal ResidualValue,
    decimal AnnualInterestRate,
    int TermMonths,
    decimal AcquisitionFee = 0);
