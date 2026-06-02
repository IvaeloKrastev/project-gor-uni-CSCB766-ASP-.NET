namespace FinanceCalculator.Application.Common;

public static class Money
{
    public static decimal Round(decimal value)
    {
        return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
