//Where the actual calculations are done
public class CalculatorService
{
    public double Add(double a, double b) => a + b;
    public double Subtract(double a, double b) => a - b;
    public double Multiply(double a, double b) => a * b;
    public double Divide(double a, double b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Division by zero is not allowed.");
        }
        return a / b;
    }
    public double Modulus(double a, double b) => a % b;

    public double Power(double a, double b) => Math.Pow(a, b);

    public double squareRoot(double a) => Math.Sqrt(a);

    public double absoluteValue(double a) => Math.Abs(a);

    public double Factorial(int a)
    {
        if (a < 0)
        {
            throw new ArgumentException("Factorial is not defined for negative numbers.");
        }
        if (a == 0 || a == 1)
        {
            return 1;
        }
        for (int i = a - 1; i >= 1; i--)
        {
            a *= i;
        }
        return a;
    }
}

//Makes sure that inputs are valid integers and not something else
    public static class InputValidator
    {
        public static bool TryGetNumbers(string a, string b, out double numA, out double numB, out string error)
        {
            error = string.Empty;

            if (!double.TryParse(a, out numA))
            {
                error = $"'{a}' is not a valid number.";
                numB = 0;
                return false;
            }

            if (!double.TryParse(b, out numB))
            {
                error = $"'{b}' is not a valid number.";
                return false;
            }

            return true;
        }
    }