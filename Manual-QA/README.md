# Manual QA Documentation

Manual test documentation for the Calculator API included in this solution.

## How to run the application
1. Open `Calculator.sln` in Visual Studio 2022 or newer.
2. Set `Calculator.Api` as the startup project.
3. Run the application.
4. Open Swagger at `http://localhost:5080/swagger` (or use the URL shown in the console).
5. Execute the test cases against `POST /api/Calculator/calculate`.

## Request example
```json
{
  "operation": "add",
  "a": 10,
  "b": 5
}
```

Expected successful response:
```json
{
  "result": 15
}
```

Supported operations: `add`, `subtract`, `multiply`, `divide`.

Division by zero and unsupported operations return HTTP 400 with an error response.

## Documents
- `Test_Plan.md` — scope and approach.
- `Test_Cases.md` — detailed test cases.
- `Checklist.md` — additional manual coverage.
- `Bug_Report_Template.md` — defect report template.
- `Test_Execution_Summary.md` — execution results template.

**Important:** Test cases start as `Not Run`. Execute them and record actual results before presenting the project as tested.
