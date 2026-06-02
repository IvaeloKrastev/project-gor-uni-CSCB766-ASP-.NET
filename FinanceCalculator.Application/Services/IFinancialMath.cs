namespace FinanceCalculator.Application.Services;

public interface IFinancialMath
{
    decimal CalculateAmortizedPayment(decimal principal, decimal annualInterestRate, int termMonths);
}
