# Test Plan

## Scope

The automated tests verify the calculator formulas and the most important business outcomes.

## Unit Tests

| Area | Test |
| --- | --- |
| Financial math | Standard amortized mortgage payment |
| Financial math | Zero-interest payment |
| Credit calculator | Builds a full amortization schedule |
| Credit calculator | Extra payments reduce payoff time and total interest |
| Refinancing calculator | Lower rate produces savings and break-even month |
| Refinancing calculator | Higher payment produces no break-even month |
| Leasing calculator | Monthly payment is depreciation plus finance charge |
| Mapping | AutoMapper profile is valid |

## Manual Test Checklist

1. Start the backend API.
2. Start the React client.
3. Submit each calculator with the default values.
4. Change interest rates and terms and confirm the results update.
5. Submit invalid values, such as negative rates or a leasing residual value above the financed amount.
6. Resize the browser to mobile width and confirm the form remains usable.

## Load Testing Suggestion

For a university presentation, a simple load test can be added with a tool such as `k6`, `Bombardier`, or `NBomber`.

Suggested target:

```text
POST /api/calculators/loan
virtual users: 25
duration: 60 seconds
success criteria: no failed requests and stable response time
```
