# Project Documentation

## Assignment

Create a responsive web application for mobile and desktop use that implements:

1. Credit calculator
2. Refinancing calculator
3. Leasing calculator

The implementation uses ASP.NET Core 8 for the backend and React for the frontend.

## Roles

Suggested project role split:

- Architect: solution structure, API contracts, dependency injection
- Designer: responsive React interface and usability
- Software engineer: calculator services and controllers
- Documentation expert: formulas, usage notes, and project documentation
- Tester: unit tests and test plan

## Technical Design

The backend is split into API and application layers.

The API layer contains controllers, request models, response models, CORS setup, error handling, and AutoMapper configuration.

The application layer contains calculation input models, result models, financial formulas, and services. This keeps business logic independent from HTTP and easy to test.

The frontend is intentionally simple. It has three tabs, one form per calculator, a result summary, the first 12 amortization rows for credit calculations, and contextual help with the formulas.

## Validation

Request DTOs use data annotations for basic validation. Service methods also validate business rules, for example:

- Principal and balance must be greater than zero.
- Interest rates cannot be negative.
- Terms must be greater than zero.
- Leasing residual value must be lower than the financed amount.

Invalid business inputs are returned by the API as HTTP 400 responses.

## Main API Endpoints

```text
POST /api/calculators/loan
POST /api/calculators/refinancing
POST /api/calculators/leasing
GET  /api/health
```

## Future Improvements

- Export amortization schedules to PDF or Excel.
- Add localization in Bulgarian.
- Add charts for principal, interest, and balance over time.
- Add integration tests with `WebApplicationFactory`.
