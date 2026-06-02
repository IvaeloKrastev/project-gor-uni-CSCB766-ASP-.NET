using FinanceCalculator.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FinanceCalculator.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCalculatorApplication(this IServiceCollection services)
    {
        services.AddSingleton<IFinancialMath, FinancialMath>();
        services.AddScoped<ILoanCalculatorService, LoanCalculatorService>();
        services.AddScoped<IRefinancingCalculatorService, RefinancingCalculatorService>();
        services.AddScoped<ILeaseCalculatorService, LeaseCalculatorService>();

        return services;
    }
}
