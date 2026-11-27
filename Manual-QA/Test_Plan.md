# Test Plan — Calculator API

## Objective
Verify arithmetic operations and input/error handling of the Calculator API.

## Scope
- Addition, subtraction, multiplication, division.
- Positive, negative, zero, and decimal operands.
- Division by zero.
- Unsupported operations.
- Missing operation and malformed request data.
- HTTP status codes and JSON response structure.

## Out of scope
- Authentication, performance/load testing, penetration testing, and UI testing.

## Test approach
Black-box functional testing, positive/negative testing, boundary value analysis, equivalence partitioning, and exploratory testing.

## Environment
- .NET 8 ASP.NET Core Web API.
- API client: Swagger UI, Postman, or curl.
- Base URL: `http://localhost:5080`.
- Endpoint: `POST /api/Calculator/calculate`.

## Entry criteria
- Application builds and starts.
- API endpoint is reachable.

## Exit criteria
- All planned cases have an execution status.
- Failures are reproducible and documented.
- Blocked and unexecuted tests are identified.

## Assumptions
The request model uses `operation`, `a`, and `b`; successful responses contain `result`; errors return HTTP 400 and an `error` field. Missing numeric operands deserialize to their default value (0) in this sample API; test this behavior and consider whether it matches the intended product requirement.
