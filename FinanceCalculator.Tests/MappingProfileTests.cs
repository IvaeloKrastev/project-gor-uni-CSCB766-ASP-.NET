using AutoMapper;
using FinanceCalculator.Api.Mapping;

namespace FinanceCalculator.Tests;

public sealed class MappingProfileTests
{
    [Fact]
    public void CalculatorMappingProfile_IsValid()
    {
        var configuration = new MapperConfiguration(config =>
        {
            config.AddProfile<CalculatorMappingProfile>();
        });

        configuration.AssertConfigurationIsValid();
    }
}
