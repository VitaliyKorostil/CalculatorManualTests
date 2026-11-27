# Manual Test Cases — Calculator API

**Precondition:** The API is running at `http://localhost:5080`.

| ID | Scenario | Priority |
|---|---|---|
| TC-001 | Add two positive integers | High |
| TC-002 | Subtract larger value from smaller | High |
| TC-003 | Multiply a negative and positive value | High |
| TC-004 | Divide two integers | High |
| TC-005 | Divide by zero | Critical |
| TC-006 | Add zero | Medium |
| TC-007 | Add decimal values | Medium |
| TC-008 | Use an unsupported operation | High |
| TC-009 | Omit operation | High |
| TC-010 | Omit operand `b` | High |
| TC-011 | Send a non-numeric operand | Medium |
| TC-012 | Send malformed JSON | Medium |

## TC-001 — Add two positive integers
**Steps**
1. Send `POST /api/Calculator/calculate`.
2. Body: `{ "operation": "add", "a": 10, "b": 5 }`.

**Expected**
- HTTP 200.
- Response JSON contains `result: 15`.

**Actual:**  
**Status:** Not Run

## TC-002 — Subtract larger value from smaller
**Steps**
1. Send body: `{ "operation": "subtract", "a": 5, "b": 10 }`.

**Expected**
- HTTP 200.
- `result` equals `-5`.

**Actual:**  
**Status:** Not Run

## TC-003 — Multiply a negative and positive value
**Steps**
1. Send body: `{ "operation": "multiply", "a": -4, "b": 3 }`.

**Expected**
- HTTP 200.
- `result` equals `-12`.

**Actual:**  
**Status:** Not Run

## TC-004 — Divide two integers
**Steps**
1. Send body: `{ "operation": "divide", "a": 15, "b": 3 }`.

**Expected**
- HTTP 200.
- `result` equals `5`.

**Actual:**  
**Status:** Not Run

## TC-005 — Divide by zero
**Steps**
1. Send body: `{ "operation": "divide", "a": 10, "b": 0 }`.

**Expected**
- HTTP 400.
- Response contains an understandable `error` message.
- No successful result is returned.

**Actual:**  
**Status:** Not Run

## TC-006 — Add zero
**Steps**
1. Send body: `{ "operation": "add", "a": 0, "b": 25 }`.

**Expected**
- HTTP 200.
- `result` equals `25`.

**Actual:**  
**Status:** Not Run

## TC-007 — Add decimal values
**Steps**
1. Send body: `{ "operation": "add", "a": 0.1, "b": 0.2 }`.

**Expected**
- HTTP 200.
- Result is mathematically equivalent to `0.3`, subject to the API's floating-point representation.
- Record the exact returned value.

**Actual:**  
**Status:** Not Run

## TC-008 — Use an unsupported operation
**Steps**
1. Send body: `{ "operation": "power", "a": 2, "b": 3 }`.

**Expected**
- HTTP 400.
- Response contains an `error` message.

**Actual:**  
**Status:** Not Run

## TC-009 — Omit operation
**Steps**
1. Send body: `{ "a": 10, "b": 5 }`.

**Expected**
- HTTP 400.
- Response indicates that a valid operation is required.

**Actual:**  
**Status:** Not Run

## TC-010 — Omit operand `b`
**Steps**
1. Send body: `{ "operation": "add", "a": 10 }`.

**Expected / observation**
- The current sample API binds a missing numeric `b` to its default value, `0`, so it is expected to return HTTP 200 and result `10`.
- From a product-quality perspective, confirm whether missing operands should instead be rejected. This is a requirement question, not automatically a defect.

**Actual:**  
**Status:** Not Run

## TC-011 — Send a non-numeric operand
**Steps**
1. Send body: `{ "operation": "add", "a": "ten", "b": 5 }`.

**Expected**
- HTTP 400 due to invalid JSON model binding.
- No successful calculation result.

**Actual:**  
**Status:** Not Run

## TC-012 — Send malformed JSON
**Steps**
1. Send an invalid JSON body, for example: `{ "operation": "add", "a": 10, `.

**Expected**
- HTTP 400.
- The API returns a controlled client error, not an unhandled server failure.

**Actual:**  
**Status:** Not Run

---

## Execution record
Set each status to `Passed`, `Failed`, `Blocked`, or `Not Run`. Add actual status code, response body, execution date, and evidence.
