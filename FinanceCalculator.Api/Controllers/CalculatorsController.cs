using AutoMapper;
using FinanceCalculator.Api.Contracts.Requests;
using FinanceCalculator.Api.Contracts.Responses;
using FinanceCalculator.Application.Models;
using FinanceCalculator.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinanceCalculator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CalculatorsController(
    IMapper mapper,
    ILoanCalculatorService loanCalculator,
    IRefinancingCalculatorService refinancingCalculator,
    ILeaseCalculatorService leaseCalculator) : ControllerBase
{
    [HttpPost("loan")]
    [ProducesResponseType<LoanCalculationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<LoanCalculationResponse> CalculateLoan(LoanCalculationRequest request)
    {
        var input = mapper.Map<LoanCalculationInput>(request);
        var result = loanCalculator.Calculate(input);

        return Ok(mapper.Map<LoanCalculationResponse>(result));
    }

    [HttpPost("refinancing")]
    [ProducesResponseType<RefinancingCalculationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<RefinancingCalculationResponse> CalculateRefinancing(RefinancingCalculationRequest request)
    {
        var input = mapper.Map<RefinancingCalculationInput>(request);
        var result = refinancingCalculator.Calculate(input);

        return Ok(mapper.Map<RefinancingCalculationResponse>(result));
    }

    [HttpPost("leasing")]
    [ProducesResponseType<LeaseCalculationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<LeaseCalculationResponse> CalculateLeasing(LeaseCalculationRequest request)
    {
        var input = mapper.Map<LeaseCalculationInput>(request);
        var result = leaseCalculator.Calculate(input);

        return Ok(mapper.Map<LeaseCalculationResponse>(result));
    }
}
