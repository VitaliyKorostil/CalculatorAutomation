# CalculatorAutomation

A small ASP.NET Core Web API with automated functional API tests written in C#.

## Requirements
- .NET 8 SDK

## Run the tests
From the solution directory:

```bash
dotnet restore
dotnet test
```

The tests use `WebApplicationFactory` and `HttpClient`, so the API is hosted in memory. No separate server process is required.

## API endpoint

`POST /api/calculator/calculate`

Example request:

```json
{
  "operation": "add",
  "firstNumber": 2,
  "secondNumber": 3
}
```

Successful response:

```json
{
  "result": 5
}
```

Supported operations: `add`, `subtract`, `multiply`, `divide`.

Division by zero and unsupported operations return HTTP 400.

## Automated coverage

1. Addition: three data sets, checks HTTP 200 and the exact calculated result.
2. Multiplication: checks HTTP 200 and the calculated result.
3. Division by zero: checks HTTP 400 and the error message.

These are functional API tests: they send HTTP requests to the running application pipeline and assert both response status and response data.
