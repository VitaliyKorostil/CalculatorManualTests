namespace Calculator.Api.Services;

public interface ICalculatorService
{
    double Calculate(string operation, double a, double b);
}
