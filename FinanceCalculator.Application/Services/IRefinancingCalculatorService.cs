using FinanceCalculator.Application.Models;

namespace FinanceCalculator.Application.Services;

public interface IRefinancingCalculatorService
{
    RefinancingCalculationResult Calculate(RefinancingCalculationInput input);
}
