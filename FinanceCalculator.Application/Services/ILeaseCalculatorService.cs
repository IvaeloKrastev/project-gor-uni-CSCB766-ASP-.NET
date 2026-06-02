using FinanceCalculator.Application.Models;

namespace FinanceCalculator.Application.Services;

public interface ILeaseCalculatorService
{
    LeaseCalculationResult Calculate(LeaseCalculationInput input);
}
