using FinanceCalculator.Application.Common;
using FinanceCalculator.Application.Models;

namespace FinanceCalculator.Application.Services;

public sealed class RefinancingCalculatorService(IFinancialMath financialMath) : IRefinancingCalculatorService
{
    public RefinancingCalculationResult Calculate(RefinancingCalculationInput input)
    {
        Validate(input);

        var currentPayment = financialMath.CalculateAmortizedPayment(
            input.CurrentBalance,
            input.CurrentAnnualInterestRate,
            input.RemainingMonths);

        var newPayment = financialMath.CalculateAmortizedPayment(
            input.CurrentBalance,
            input.NewAnnualInterestRate,
            input.NewTermMonths);

        var upfrontCosts = input.ClosingCosts + input.PrepaymentPenalty;
        var monthlySavings = currentPayment - newPayment;
        var totalCurrentCost = currentPayment * input.RemainingMonths;
        var totalNewCost = newPayment * input.NewTermMonths + upfrontCosts;
        var netSavings = totalCurrentCost - totalNewCost;
        int? breakEvenMonths = monthlySavings > 0
            ? (int)Math.Ceiling(upfrontCosts / monthlySavings)
            : null;

        return new RefinancingCalculationResult(
            currentPayment,
            newPayment,
            Money.Round(monthlySavings),
            Money.Round(totalCurrentCost),
            Money.Round(totalNewCost),
            Money.Round(netSavings),
            breakEvenMonths);
    }

    private static void Validate(RefinancingCalculationInput input)
    {
        if (input.CurrentBalance <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input.CurrentBalance), "Current balance must be greater than zero.");
        }

        if (input.CurrentAnnualInterestRate < 0 || input.NewAnnualInterestRate < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input), "Interest rates cannot be negative.");
        }

        if (input.RemainingMonths <= 0 || input.NewTermMonths <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input), "Terms must be greater than zero.");
        }

        if (input.ClosingCosts < 0 || input.PrepaymentPenalty < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input), "Costs cannot be negative.");
        }
    }
}
