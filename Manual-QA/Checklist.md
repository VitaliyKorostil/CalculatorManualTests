# Manual QA Checklist — Calculator API

## Arithmetic
- [ ] Addition with two positive numbers.
- [ ] Addition with negative numbers.
- [ ] Addition with zero.
- [ ] Subtraction resulting in a negative number.
- [ ] Multiplication with positive and negative values.
- [ ] Multiplication by zero.
- [ ] Exact division.
- [ ] Division resulting in a decimal.
- [ ] Division by zero is rejected.

## Input and validation
- [ ] Unsupported operation is rejected.
- [ ] Operation field is missing.
- [ ] Operation field is empty or whitespace.
- [ ] Operand `a` is missing.
- [ ] Operand `b` is missing.
- [ ] Operand is null.
- [ ] Operand is a string instead of a number.
- [ ] Request body is empty.
- [ ] JSON is malformed.
- [ ] Very large and very small numbers are handled consistently.

## API behavior
- [ ] Successful request returns HTTP 200.
- [ ] Invalid request returns an appropriate 4xx status.
- [ ] Response JSON has the expected fields.
- [ ] Error response contains a useful message.
- [ ] Error response does not expose stack traces.
- [ ] API remains available after an invalid request.
- [ ] Unsupported HTTP method is handled appropriately.
- [ ] Unknown route returns an appropriate 4xx response.

## Exploratory ideas
- [ ] Compare `a + b` with `b + a`.
- [ ] Try operation names with different letter casing.
- [ ] Try leading/trailing whitespace in operation.
- [ ] Repeat identical requests and compare responses.
- [ ] Send valid requests after invalid requests.
