# Finance Calculator

University project built with ASP.NET Core 8 and React.

The application contains three responsive calculators:

- Credit calculator with monthly payment and amortization schedule
- Refinancing calculator with monthly savings, total cost comparison, and break-even month
- Leasing calculator with depreciation charge, finance charge, and total lease cost

## Solution Structure

```text
FinanceCalculator.Api          ASP.NET Core Web API, controllers, API contracts, AutoMapper profile
FinanceCalculator.Application  Calculator models, services, formulas, dependency registration
FinanceCalculator.Tests        xUnit tests for formulas, services, and AutoMapper configuration
client                         Simple React + Vite frontend
docs                           Project notes and test plan
```

For a fuller explanation of the architecture, technology choices, DTOs, records, AutoMapper, React, and sources, see:

```text
docs/ARCHITECTURE_RATIONALE.md
```

## Backend Architecture

- Controllers receive request DTOs and return response DTOs.
- AutoMapper maps API contracts to application models.
- Services contain the business logic and are covered by unit tests.
- The API exposes:
  - `POST /api/calculators/loan`
  - `POST /api/calculators/refinancing`
  - `POST /api/calculators/leasing`
  - `GET /api/health`

## Formulas

Credit payment:

```text
payment = P * r * (1 + r)^n / ((1 + r)^n - 1)
```

Where `P` is principal, `r` is monthly interest rate, and `n` is the term in months.

Refinancing:

```text
monthly savings = current monthly payment - new monthly payment
net savings = total current cost - total new cost
break-even months = upfront costs / monthly savings
```

Leasing:

```text
amount financed = asset price - down payment + acquisition fee
depreciation charge = (amount financed - residual value) / term months
finance charge = (amount financed + residual value) * (APR / 2400)
monthly payment = depreciation charge + finance charge
```

## Run Backend

```powershell
dotnet restore FinanceCalculator.sln --configfile NuGet.Config
dotnet run --project FinanceCalculator.Api
```

The HTTPS profile runs on `https://localhost:7280`.

The React development proxy expects the API on `http://localhost:5197`, which is the default HTTP profile from `FinanceCalculator.Api/Properties/launchSettings.json`.

## Run Frontend

```powershell
cd client
npm install
npm run dev
```

The React client runs on `http://localhost:5173` and proxies `/api` requests to the ASP.NET Core API.

## Test

```powershell
dotnet test FinanceCalculator.sln
```

Current test coverage focuses on formula correctness, amortization behavior, refinancing decisions, leasing calculations, and AutoMapper configuration.
