namespace Calculator;

// A 'static class' = a class you never instantiate (no 'new CalcEngine()').
// Think of it like a JS module that only exports functions.
public static class CalcEngine
{
    // 'double' is a floating-point number type (like JS's Number). It can hold decimals, and is more precise than 'float'.
    // Methods must declare what type they return (here, 'double'), and the parameters they take (here, two doubles).
    // 'static' means you can call these methods directly on the class (e.g. 'CalcEngine.Add(2, 3)') without creating an instance.
    public static double Add(double a, double b) => a + b;

    public static double Subtract(double a, double b) => a - b;

    public static double Multiply(double a, double b) => a * b;

    // Throws an exception on divide by zero instead of returning Infinity (unlike JS).
    public static double Divide(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("Cannot divide by zero.");
        return a / b;
    }

    // Returns 'double?' - a nullable double. It can be number OR null. This is useful for handling invalid operators.
    // In JS you'd just return null from a function typed as number | null, but in C# you have to explicitly declare it as nullable with '?'.
    public static double? Calculate(double a, string op, double b)
    {
        return op switch
        {
            "+" => Add(a, b),
            "-" => Subtract(a, b),
            "*" => Multiply(a, b),
            "/" => Divide(a, b),
            _ => null // '_' is the default case (like 'default:' in JS switch)
        };
    }
}
