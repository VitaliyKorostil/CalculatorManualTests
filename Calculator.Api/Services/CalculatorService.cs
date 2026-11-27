namespace Calculator.Api.Services;

public sealed class CalculatorService : ICalculatorService
{
    public double Calculate(string operation, double a, double b)
    {
        return operation.Trim().ToLowerInvariant() switch
        {
            "add" => a + b,
            "subtract" => a - b,
            "multiply" => a * b,
            "divide" when b != 0 => a / b,
            "divide" => throw new DivideByZeroException("Division by zero is not allowed."),
            _ => throw new ArgumentException($"Unsupported operation: {operation}.")
        };
    }
}
