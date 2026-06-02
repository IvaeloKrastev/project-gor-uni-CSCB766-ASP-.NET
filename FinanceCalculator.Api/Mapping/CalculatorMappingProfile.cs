using AutoMapper;
using FinanceCalculator.Api.Contracts.Requests;
using FinanceCalculator.Api.Contracts.Responses;
using FinanceCalculator.Application.Models;

namespace FinanceCalculator.Api.Mapping;

public sealed class CalculatorMappingProfile : Profile
{
    public CalculatorMappingProfile()
    {
        CreateMap<LoanCalculationRequest, LoanCalculationInput>();
        CreateMap<LoanCalculationResult, LoanCalculationResponse>();
        CreateMap<AmortizationMonth, AmortizationMonthResponse>();

        CreateMap<RefinancingCalculationRequest, RefinancingCalculationInput>();
        CreateMap<RefinancingCalculationResult, RefinancingCalculationResponse>();

        CreateMap<LeaseCalculationRequest, LeaseCalculationInput>();
        CreateMap<LeaseCalculationResult, LeaseCalculationResponse>();
    }
}
