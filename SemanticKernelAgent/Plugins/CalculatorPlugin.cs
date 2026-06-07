using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace SemanticKernelAgent.Plugins;

/// <summary>
/// Provides basic and scientific arithmetic operations as kernel functions.
/// </summary>
public sealed class CalculatorPlugin
{
    [KernelFunction("add")]
    [Description("Adds two numbers and returns the result.")]
    public double Add(
        [Description("First operand")] double a,
        [Description("Second operand")] double b) => a + b;

    [KernelFunction("subtract")]
    [Description("Subtracts the second number from the first.")]
    public double Subtract(
        [Description("Minuend")] double a,
        [Description("Subtrahend")] double b) => a - b;

    [KernelFunction("multiply")]
    [Description("Multiplies two numbers together.")]
    public double Multiply(
        [Description("First factor")] double a,
        [Description("Second factor")] double b) => a * b;

    [KernelFunction("divide")]
    [Description("Divides the first number by the second. Returns an error if the divisor is zero.")]
    public string Divide(
        [Description("Dividend")] double a,
        [Description("Divisor (must not be zero)")] double b)
    {
        if (b == 0)
            return "Error: division by zero is undefined.";
        return (a / b).ToString("G");
    }

    [KernelFunction("power")]
    [Description("Raises a base to an exponent and returns the result.")]
    public double Power(
        [Description("Base number")] double baseValue,
        [Description("Exponent")] double exponent) =>
        Math.Pow(baseValue, exponent);

    [KernelFunction("square_root")]
    [Description("Calculates the square root of a non-negative number.")]
    public string SquareRoot(
        [Description("Non-negative number to take the square root of")] double number)
    {
        if (number < 0)
            return "Error: square root of a negative number is not real.";
        return Math.Sqrt(number).ToString("G");
    }

    [KernelFunction("modulo")]
    [Description("Returns the remainder of integer division of the first number by the second.")]
    public string Modulo(
        [Description("Dividend")] double a,
        [Description("Divisor (must not be zero)")] double b)
    {
        if (b == 0)
            return "Error: modulo by zero is undefined.";
        return (a % b).ToString("G");
    }

    [KernelFunction("percentage")]
    [Description("Calculates what percentage 'part' is of 'total'. E.g. percentage(25, 200) returns 12.5.")]
    public string Percentage(
        [Description("Part value")] double part,
        [Description("Total value")] double total)
    {
        if (total == 0)
            return "Error: total cannot be zero.";
        return $"{(part / total * 100):G}%";
    }
}
