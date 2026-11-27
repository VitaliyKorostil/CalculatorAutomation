namespace Calculator.Api.Services;

public sealed class CalculatorService
{
    public double Calculate(string operation, double firstNumber, double secondNumber)
    {
        return operation.Trim().ToLowerInvariant() switch
        {
            "add" => firstNumber + secondNumber,
            "subtract" => firstNumber - secondNumber,
            "multiply" => firstNumber * secondNumber,
            "divide" when secondNumber != 0 => firstNumber / secondNumber,
            "divide" => throw new DivideByZeroException("Division by zero is not allowed."),
            _ => throw new ArgumentException($"Unsupported operation: {operation}")
        };
    }
}
