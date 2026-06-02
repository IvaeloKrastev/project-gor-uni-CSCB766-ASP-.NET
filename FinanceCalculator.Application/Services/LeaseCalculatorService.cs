using FinanceCalculator.Application.Common;
using FinanceCalculator.Application.Models;

namespace FinanceCalculator.Application.Services;

public sealed class LeaseCalculatorService : ILeaseCalculatorService
{
    public LeaseCalculationResult Calculate(LeaseCalculationInput input)
    {
        Validate(input);

        var amountFinanced = input.AssetPrice - input.DownPayment + input.AcquisitionFee;
        var depreciationCharge = (amountFinanced - input.ResidualValue) / input.TermMonths;
        var moneyFactor = input.AnnualInterestRate / 2400;
        var financeCharge = (amountFinanced + input.ResidualValue) * moneyFactor;
        var monthlyPayment = depreciationCharge + financeCharge;
        var totalLeaseCost = monthlyPayment * input.TermMonths + input.DownPayment;

        return new LeaseCalculationResult(
            Money.Round(amountFinanced),
            Money.Round(depreciationCharge),
            Money.Round(financeCharge),
            Money.Round(monthlyPayment),
            Money.Round(totalLeaseCost));
    }

    private static void Validate(LeaseCalculationInput input)
    {
        if (input.AssetPrice <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input.AssetPrice), "Asset price must be greater than zero.");
        }

        if (input.DownPayment < 0 || input.AcquisitionFee < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input), "Payments and fees cannot be negative.");
        }

        if (input.ResidualValue < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input.ResidualValue), "Residual value cannot be negative.");
        }

        if (input.AssetPrice - input.DownPayment + input.AcquisitionFee <= input.ResidualValue)
        {
            throw new ArgumentOutOfRangeException(nameof(input.ResidualValue), "Residual value must be lower than the financed amount.");
        }

        if (input.AnnualInterestRate < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input.AnnualInterestRate), "Interest rate cannot be negative.");
        }

        if (input.TermMonths <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input.TermMonths), "Term must be greater than zero.");
        }
    }
}
