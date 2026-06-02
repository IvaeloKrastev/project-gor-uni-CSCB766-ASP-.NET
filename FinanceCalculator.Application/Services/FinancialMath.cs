using FinanceCalculator.Application.Common;

namespace FinanceCalculator.Application.Services;

public sealed class FinancialMath : IFinancialMath
{
    public decimal CalculateAmortizedPayment(decimal principal, decimal annualInterestRate, int termMonths)
    {
        if (principal <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(principal), "Principal must be greater than zero.");
        }

        if (annualInterestRate < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(annualInterestRate), "Interest rate cannot be negative.");
        }

        if (termMonths <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(termMonths), "Term must be greater than zero.");
        }

        if (annualInterestRate == 0)
        {
            return Money.Round(principal / termMonths);
        }

        var monthlyRate = (double)(annualInterestRate / 100 / 12);
        var factor = Math.Pow(1 + monthlyRate, termMonths);
        var payment = (double)principal * monthlyRate * factor / (factor - 1);

        return Money.Round((decimal)payment);
    }
}
