namespace Calculator.Api.Models;

public sealed class CalculationRequest
{
    public string Operation { get; init; } = string.Empty;
    public double FirstNumber { get; init; }
    public double SecondNumber { get; init; }
}
