// 'using' is like JS 'import' - brings a namespace into scope. It allows us to use the classes and methods defined in the 'Calculator' namespace (which is in Calculator.cs).
// In .NET 6+, 'top-level statements' allow us to write code directly in the file without needing to wrap it in a 'Main' method or a class (like a Node.js script). 
// This is why we can just call 'Console.WriteLine' directly here.

using Calculator;

Console.WriteLine("Hello, World!");
Console.WriteLine("=== C# Calculator Console App ===");
Console.WriteLine("Operators: +, -, *, /");
Console.WriteLine("Type 'exit' to quit.\n");

// Classic while loop (same as JS) to keep the app running until the user types 'exit'.
while (true)
{
    Console.WriteLine("Enter expression (e.g. 2 + 3):");

    // 'Console.ReadLine()' reads a line of input from the user. It can return null if the input stream is closed.
    // '??' is the null-coalescing operator. If 'Console.ReadLine()' returns null (e.g. if input is closed), it will use an empty string instead.
    string input = Console.ReadLine() ?? "";

    if (input.Trim().ToLower() == "exit")
        break;

    // string.Split() is like JS's String.split(). It splits the input into parts based on spaces. 
    // 'StringSplitOptions.RemoveEmptyEntries' ensures that multiple spaces don't create empty parts.
    string[] parts = input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

    if (parts.Length != 3)
    {
        Console.WriteLine(" Invalid format. Use: <number> <operator> <number>\n");
        continue;
    }

    // 'double.TryParse()' is safeer than double.Parse() - it won't throw error on bad input.
    // 'double.TryParse()' tries to convert a string to a double. 
    // It returns true if successful, and outputs the result in the 'out' parameter.
    // 'out' is C#'s way of returning multiple values from a method. Here, it allows us to get the parsed number if the conversion is successful.
    // In JS you'd destucture: const [ok, a] = tryParse(parts[0]) but in C# you have to use 'out' parameters instead.
    if (!double.TryParse(parts[0], out double a) || !double.TryParse(parts[2], out double b))
    {
        Console.WriteLine(" Invalid numbers. Please enter valid numeric values.\n");
        continue;
    }

    string op = parts[1];

    // 'try-catch' is C#'s way of handling exceptions (similar to JS).
    // If any code inside the 'try' block throws an exception, control will jump to the 'catch' block.
    try
    {
        // double? means the result can be a double or null. 
        // This is useful for handling invalid or unknown operators without throwing an exception.
        double? result = CalcEngine.Calculate(a, op, b);

        if (result is null)
            Console.WriteLine($" Unknown operator '{op}'. Use: +, -, *, /\n");
        else
            // String interpolation with $ prefix - same as JS template literal '${}'.
            Console.WriteLine($" {a} {op} {b} = {result}\n");

    }
    catch (DivideByZeroException ex)
    {
        // ex.Message holds the message we passed when throwing the exception (same as JS Error.message) in CalcEngine.Divide().
        Console.WriteLine($" Error: {ex.Message}\n");
    }
}

Console.WriteLine("Goodbye!");