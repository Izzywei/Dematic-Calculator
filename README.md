# Izzy Calculator

A C# ASP.NET Core calculator service that accepts XML or JSON over HTTP POST and returns the result as XML. It supports nested operations through recursive evaluation.

## Requirements

- .NET 10 SDK
- Postman or another HTTP client for manual API checks

## Run

Run these commands from the file directory:


```bash
cd Calculator
dotnet run --launch-profile http
```

The HTTP profile uses `http://localhost:4000`. Use the address printed by the application if the launch settings change.

## API

```text
POST http://localhost:4000/Calculator/calculate
```

Set `Content-Type` to `application/xml` or `application/json`, and `Accept` to `application/xml`. In Postman, select Body > raw and paste one of the examples below.

Operation IDs are case-sensitive:

| ID | Calculation |
| --- | --- |
| Plus | Addition |
| Subtraction | Subtraction |
| Multiplication | Multiplication |
| Division | Division |

### XML request

```xml
<Maths>
  <Operation ID="Plus">
    <Value>2</Value>
    <Value>3</Value>
    <Operation ID="Multiplication">
      <Value>4</Value>
      <Value>5</Value>
    </Operation>
  </Operation>
</Maths>
```

### JSON request

```json
{
  "Maths": {
    "Operation": {
      "@ID": "Plus",
      "Value": ["2", "3"],
      "Operation": {
        "@ID": "Multiplication",
        "Value": ["4", "5"]
      }
    }
  }
}
```

Both requests represent `2 + 3 + (4 * 5)` and should return HTTP 200 with an XML-serialized double containing `25`.

Unsupported content types return HTTP 415. Exceptions caught by the controller return HTTP 400 with the exception message.

The separate `GET /calculate` endpoint is a development example that always calculates `5 + 4`; it does not process request expressions.

## Design
## Design

The application is organised into Model, Controller and Service layers:

- **Model** represents an operation, including its ID, numeric values and child operations.
- **Controller** receives HTTP requests, selects the XML or JSON parser and returns the calculation result as XML.
- **Service** selects the mathematical operation by ID and recursively calculates child operations.

`IMathOperation` defines a common interface for calculating two numbers. `MathOperation` is the abstract base class, with addition, subtraction, multiplication and division implemented as subclasses.

The XML and JSON parsers convert requests into the same `Operation` model, keeping input handling separate from calculation logic. Node names are configurable through `appsettings.json`.

For each operation, direct values are followed by the results of child operations. The service combines these operands from left to right, including for subtraction and division. Calculations use `double`.

## Input format configuration

The node names are configured in `Calculator/appsettings.json`:

```json
"InputFormat": {
  "RootName": "Maths",
  "OperationName": "Operation",
  "ValueName": "Value"
}
```

To use the alternative assessment format, change the section to:

```json
"InputFormat": {
  "RootName": "MyMaths",
  "OperationName": "MyOperation",
  "ValueName": "Value"
}
```

Restart the service and use matching names throughout the request, including nested operations. No C# changes are needed for these node renames. One naming profile is active at a time. XML `ID`, JSON `@ID` and operation IDs remain unchanged.

## Automated tests

```bash
dotnet test ./Calculator.Tests/Calculator.Tests.csproj
```

The current five xUnit tests cover:

- Two-number addition
- Addition of several values
- Nested operations with only child operands at the parent
- Parsing nested XML into the model
- Parsing nested JSON and calculating 25

The current tests do not cover every operation or invalid input. HTTP behavior can be checked manually using Postman; this repository does not include automated controller tests or a Postman collection.
