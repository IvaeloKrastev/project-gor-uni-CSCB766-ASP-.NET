using FinanceCalculator.Application.Models;

namespace FinanceCalculator.Application.Services;

public interface ILoanCalculatorService
{
    LoanCalculationResult Calculate(LoanCalculationInput input);
}
