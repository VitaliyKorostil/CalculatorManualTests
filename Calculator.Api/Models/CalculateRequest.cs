namespace Calculator.Api.Models;

public sealed class CalculateRequest
{
    public string? Operation { get; init; }
    public double A { get; init; }
    public double B { get; init; }
}
