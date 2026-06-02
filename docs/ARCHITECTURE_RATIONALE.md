# Finance Calculator Architecture and Rationale

## 1. Project Summary

This project is a responsive financial calculator web application created for a university ASP.NET assignment. The assignment requires a working web product and supporting documentation. The product contains three calculators:

1. Credit calculator
2. Refinancing calculator
3. Leasing calculator

The solution was implemented with ASP.NET Core 8 for the backend and React for the frontend. The backend follows a layered structure with controllers, request and response models, AutoMapper configuration, calculation services, and unit tests. The frontend is intentionally simple because the main academic value of this project is the correctness, structure, and testability of the business logic.

## 2. Information Sources

The main source for the requirements is the provided university PDF:

```text
C:\Users\Ivaelo\Downloads\Plan ASP.NET Finansov kalkulator.pdf
```

The PDF states that the application must be a responsive web application or mobile-friendly website and must contain:

- A credit calculator
- A refinancing calculator
- A leasing calculator
- HTML5 and CSS3
- ASP.NET / .NET implementation
- Contextual help or documentation inside the application
- Automated tests and explanation of testing work

The PDF also references calculator behavior similar to calculators from `moitepari.bg`. Because those calculators are external examples, the project implements standard financial formulas that match the expected financial concepts:

- Amortized loan payment
- Total interest and amortization schedule
- Refinancing cost comparison and break-even month
- Leasing depreciation and finance charge

Official technical sources used for design decisions:

- Microsoft Learn, ASP.NET Core Web API controllers: `https://learn.microsoft.com/en-us/aspnet/core/web-api/`
- Microsoft Learn, controller-based ASP.NET Core Web API tutorial for .NET 8: `https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api?view=aspnetcore-8.0`
- Microsoft Learn, dependency injection in ASP.NET Core: `https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-8.0`
- Microsoft Learn, C# record types: `https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/records`
- AutoMapper documentation: `https://docs.automapper.io/en/stable/`
- AutoMapper Getting Started Guide: `https://docs.automapper.io/en/stable/Getting-started.html`
- React official documentation about component state: `https://react.dev/learn/state-a-components-memory`
- React official API reference for class components: `https://react.dev/reference/react/Component`
- Vite official guide: `https://vite.dev/guide/`
- xUnit.net getting started documentation: `https://xunit.net/docs/getting-started/v3/getting-started`

## 3. Why This Architecture Was Chosen

The project is split into four main parts:

```text
FinanceCalculator.Api
FinanceCalculator.Application
FinanceCalculator.Tests
client
```

This structure was chosen because it is closer to a professional project than putting all code directly inside controllers. A small university project could technically be written with only one Web API project, but that would mix HTTP logic, validation, formulas, and tests in the same place. That approach becomes difficult to explain, test, and extend.

The chosen structure separates responsibilities:

- `FinanceCalculator.Api` handles HTTP requests and responses.
- `FinanceCalculator.Application` contains business models and calculator services.
- `FinanceCalculator.Tests` verifies the formula and service behavior.
- `client` contains the React user interface.

This makes the project easier to maintain because changes in one area do not force unnecessary changes in another. For example, if the frontend is redesigned later, the calculation services do not need to change. If a formula is improved, the controllers and React forms can stay the same.

## 4. Backend Design

### 4.1 ASP.NET Core 8

ASP.NET Core 8 was selected because the project request required `.NET 8`, and because ASP.NET Core is the standard Microsoft framework for creating modern web APIs with C#. Microsoft documentation describes ASP.NET Core Web API controllers as classes that handle HTTP requests and usually derive from `ControllerBase`.

The API project uses controller-based endpoints instead of putting all endpoints directly in `Program.cs`. Minimal APIs are useful for very small services, but controllers are easier to organize for a university project where the evaluator expects to see controllers, models, and clear file separation.

The controller used in this project is:

```text
FinanceCalculator.Api/Controllers/CalculatorsController.cs
```

It exposes:

```text
POST /api/calculators/loan
POST /api/calculators/refinancing
POST /api/calculators/leasing
GET  /api/health
```

### 4.2 Application Layer

The application layer contains the business logic:

```text
FinanceCalculator.Application/Services
FinanceCalculator.Application/Models
```

The calculator services are:

- `LoanCalculatorService`
- `RefinancingCalculatorService`
- `LeaseCalculatorService`
- `FinancialMath`

This design makes the formulas testable without starting a web server. A unit test can create the service directly, pass input data, and verify the result. That is better than testing only through HTTP because formula errors can be found faster and more precisely.

### 4.3 Dependency Injection

The services are registered in:

```text
FinanceCalculator.Application/DependencyInjection.cs
```

ASP.NET Core has built-in dependency injection. Microsoft documentation explains dependency injection as a pattern for achieving inversion of control between classes and their dependencies. In this project, controllers do not manually create calculator services. Instead, services are registered once and injected into the controller constructor.

This has three benefits:

- The controller is simpler.
- Services can be replaced or mocked in future tests.
- The project follows common ASP.NET Core patterns.

## 5. Why Records Were Used Instead of Normal Classes

The application models use C# records for calculation inputs and results. Examples:

```text
LoanCalculationInput
LoanCalculationResult
RefinancingCalculationInput
RefinancingCalculationResult
LeaseCalculationInput
LeaseCalculationResult
```

Records were chosen because these types are mainly data containers. Their purpose is to hold values such as principal, interest rate, term, payment, total cost, and schedule rows. They do not represent database entities and they do not need object identity.

Microsoft documentation explains that C# records are useful when:

- The type's main role is storing data.
- Two instances with the same values should be considered equal.
- Immutable-style data is preferred.
- Readable generated output is useful.

That matches the calculation models very well. For example, two loan inputs with the same principal, interest rate, and term should be considered the same input. A record gives value-based equality automatically, while a normal class uses reference equality by default unless custom equality is written.

Records also make the code shorter and clearer. Instead of writing many properties and constructors manually, a model can be expressed like this:

```csharp
public sealed record LoanCalculationInput(
    decimal Principal,
    decimal AnnualInterestRate,
    int TermMonths,
    decimal ExtraMonthlyPayment = 0);
```

This is easier to read in documentation and easier to test.

Normal classes were still used for API request DTOs because ASP.NET model binding and validation attributes are clearer with property-based request objects:

```csharp
public sealed class LoanCalculationRequest
{
    [Range(0.01, 1_000_000_000)]
    public decimal Principal { get; init; }
}
```

So the project uses both:

- Request DTO classes for HTTP input and validation.
- Application records for immutable calculation data and results.

This is intentional, not accidental.

## 6. Why DTOs Were Used

DTO means Data Transfer Object. DTOs are used to define the shape of data entering and leaving the API.

The project has request DTOs:

```text
FinanceCalculator.Api/Contracts/Requests
```

And response DTOs:

```text
FinanceCalculator.Api/Contracts/Responses
```

DTOs were chosen because API models and business models have different responsibilities.

Request DTOs are responsible for:

- Receiving JSON from the frontend.
- Validating basic ranges with attributes like `[Range]`.
- Keeping HTTP input separate from calculation logic.

Response DTOs are responsible for:

- Returning clean JSON to the frontend.
- Avoiding direct exposure of internal service implementation details.
- Making the API contract clear.

This separation is useful in professional projects because the API contract can evolve independently from the internal implementation.

## 7. Why AutoMapper Was Used

AutoMapper was used to map between API DTOs and application models:

```text
FinanceCalculator.Api/Mapping/CalculatorMappingProfile.cs
```

The official AutoMapper documentation describes AutoMapper as a convention-based object-object mapper. Its purpose is to transform one object type into another object type, especially when moving data across layer boundaries.

In this project, AutoMapper maps:

```text
LoanCalculationRequest -> LoanCalculationInput
LoanCalculationResult  -> LoanCalculationResponse
```

And similarly for refinancing and leasing.

AutoMapper was chosen because it demonstrates a common professional ASP.NET pattern. Without AutoMapper, each controller would manually copy properties:

```csharp
var input = new LoanCalculationInput(
    request.Principal,
    request.AnnualInterestRate,
    request.TermMonths,
    request.ExtraMonthlyPayment);
```

Manual mapping is acceptable in very small projects, but it becomes repetitive as the number of DTOs grows. AutoMapper keeps controllers focused on request handling instead of property copying.

The project also includes a unit test that validates the AutoMapper configuration:

```text
FinanceCalculator.Tests/MappingProfileTests.cs
```

This is important because mapping errors can otherwise appear only at runtime.

## 8. Why React Was Chosen

The assignment allows jQuery or a suitable JavaScript framework. React was chosen because it is widely used, well documented, and appropriate for building interactive form-based interfaces.

The frontend needs to manage:

- The selected calculator tab
- Form values
- Loading state
- Error messages
- API results
- Optional amortization table

React is a good fit because its component state model is designed for user interfaces that change after interaction. The official React documentation explains that components often need to remember information such as user input or selected items, and that this is handled with state.

The project uses function components and React hooks, specifically `useState` and `useMemo`, instead of class components. React's current documentation supports class components but recommends function components for new code.

React was also chosen instead of jQuery because this project has multiple related UI states. jQuery can handle simple DOM manipulation, but React makes the interface easier to reason about because the UI is rendered from state. When the result changes, React updates the displayed output automatically.

The frontend was kept simple on purpose:

- No Redux
- No complex routing
- No UI component library
- No unnecessary animations
- No backend-generated pages

This keeps the project easier to present and maintain.

## 9. Why Vite Was Used

Vite was chosen as the React development tool because it is simple and fast for modern frontend projects. It provides a development server, React support through a plugin, and a production build command.

The frontend is stored in:

```text
client
```

The Vite development server uses:

```text
http://localhost:5173
```

API calls are proxied to the ASP.NET Core backend in:

```text
client/vite.config.js
```

This lets the frontend call `/api/...` without hardcoding the full backend URL in every request.

## 10. Calculation Logic

### 10.1 Credit Calculator

The credit calculator uses the standard amortized loan formula:

```text
payment = P * r * (1 + r)^n / ((1 + r)^n - 1)
```

Where:

- `P` is the loan principal.
- `r` is the monthly interest rate.
- `n` is the number of monthly payments.

If the interest rate is zero, the payment is calculated as:

```text
payment = principal / termMonths
```

The service also builds an amortization schedule. Each month contains:

- Payment
- Principal part
- Interest part
- Remaining balance

The service handles small rounding differences by closing the final balance on the last month.

### 10.2 Refinancing Calculator

The refinancing calculator compares the current loan with a new loan offer.

It calculates:

- Current monthly payment
- New monthly payment
- Monthly savings
- Total current cost
- Total new cost
- Net savings
- Break-even month

The break-even month is calculated only when the new monthly payment is lower than the current payment:

```text
breakEvenMonths = ceiling(upfrontCosts / monthlySavings)
```

If the new payment is not lower, there is no break-even month.

### 10.3 Leasing Calculator

The leasing calculator uses a common leasing structure:

```text
amount financed = asset price - down payment + acquisition fee
depreciation charge = (amount financed - residual value) / term months
finance charge = (amount financed + residual value) * money factor
money factor = APR / 2400
monthly payment = depreciation charge + finance charge
```

This produces a clear monthly payment and separates the result into depreciation and finance cost, which is useful for explaining the calculation.

## 11. Validation and Error Handling

Validation happens in two places.

The API request DTOs use data annotations such as:

```csharp
[Range(0.01, 1_000_000_000)]
```

This catches invalid HTTP input before the business service is called.

The application services also validate business rules, for example:

- Principal must be greater than zero.
- Interest rate cannot be negative.
- Term must be greater than zero.
- Leasing residual value must be lower than the financed amount.

The API has centralized exception handling in `Program.cs`. Business input problems return HTTP 400 with a readable JSON message. Unexpected errors return HTTP 500.

## 12. Testing Approach

The test project uses xUnit:

```text
FinanceCalculator.Tests
```

xUnit was chosen because it is a common .NET testing framework and works well with the .NET CLI. The xUnit documentation provides examples for writing and running .NET tests from the command line.

The tests cover:

- Standard amortized payment calculation
- Zero-interest payment calculation
- Full credit amortization schedule
- Extra payment reducing payoff time and interest
- Refinancing savings and break-even behavior
- Refinancing case with no break-even
- Leasing formula
- AutoMapper configuration validity

Current command:

```powershell
dotnet test FinanceCalculator.sln
```

At the time this documentation was written, the backend test suite passed:

```text
Passed: 8
Failed: 0
Skipped: 0
```

## 13. Why This Is More Professional Than a Basic Project

A basic student version could place all formulas directly inside JavaScript or inside a single ASP.NET controller. This project uses a more professional structure:

- Business logic is separated from HTTP logic.
- Controllers are thin.
- Services are injected with dependency injection.
- DTOs define clean API contracts.
- AutoMapper handles layer mapping.
- Records are used for immutable calculation data.
- Unit tests verify important calculations.
- Documentation explains the formulas and design decisions.
- The React frontend stays simple but functional.

This makes the solution easier to defend during presentation because each major design choice has a clear reason.

## 14. Limitations

The formulas are standard financial formulas and are suitable for an educational calculator. Real bank calculators can include additional details such as:

- Fees
- Insurance
- Taxes
- Changing interest rates
- Grace periods
- Different repayment plans
- Bank-specific rounding rules

Those were not included because the assignment focuses on implementing the main calculator functionality and demonstrating professional software structure.

## 15. Future Improvements

The following improvements could be added later:

- Bulgarian language interface
- PDF export for reports
- Excel export for amortization schedule
- Charts for balance and interest over time
- Integration tests for the API endpoints
- Load tests for calculator endpoints
- User accounts for saving calculation scenarios
