namespace FinanceCalculator.Application.Models;

public sealed record LoanCalculationInput(
    decimal Principal,
    decimal AnnualInterestRate,
    int TermMonths,
    decimal ExtraMonthlyPayment = 0);
