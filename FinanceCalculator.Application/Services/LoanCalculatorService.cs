using FinanceCalculator.Application.Common;
using FinanceCalculator.Application.Models;

namespace FinanceCalculator.Application.Services;

public sealed class LoanCalculatorService(IFinancialMath financialMath) : ILoanCalculatorService
{
    public LoanCalculationResult Calculate(LoanCalculationInput input)
    {
        Validate(input);

        var monthlyPayment = financialMath.CalculateAmortizedPayment(
            input.Principal,
            input.AnnualInterestRate,
            input.TermMonths);

        var monthlyRate = input.AnnualInterestRate / 100 / 12;
        var balance = input.Principal;
        var totalPayment = 0m;
        var schedule = new List<AmortizationMonth>();

        for (var month = 1; balance > 0.005m && month <= input.TermMonths; month++)
        {
            var interest = balance * monthlyRate;
            var paymentBudget = monthlyPayment + input.ExtraMonthlyPayment;
            var principalPayment = paymentBudget - interest;

            if (principalPayment <= 0)
            {
                throw new InvalidOperationException("The payment is not high enough to reduce the loan balance.");
            }

            if (principalPayment > balance || month == input.TermMonths)
            {
                principalPayment = balance;
            }

            var actualPayment = principalPayment + interest;
            balance -= principalPayment;
            totalPayment += actualPayment;

            schedule.Add(new AmortizationMonth(
                month,
                Money.Round(actualPayment),
                Money.Round(principalPayment),
                Money.Round(interest),
                Money.Round(balance < 0.005m ? 0 : balance)));
        }

        return new LoanCalculationResult(
            monthlyPayment,
            Money.Round(totalPayment),
            Money.Round(totalPayment - input.Principal),
            schedule.Count,
            schedule);
    }

    private static void Validate(LoanCalculationInput input)
    {
        if (input.Principal <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input.Principal), "Principal must be greater than zero.");
        }

        if (input.AnnualInterestRate < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input.AnnualInterestRate), "Interest rate cannot be negative.");
        }

        if (input.TermMonths <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input.TermMonths), "Term must be greater than zero.");
        }

        if (input.ExtraMonthlyPayment < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input.ExtraMonthlyPayment), "Extra payment cannot be negative.");
        }
    }
}
