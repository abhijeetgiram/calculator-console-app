# Calculator Console App

📚 **[CSHARP_DOTNET_GUIDE.md](./CSHARP_DOTNET_GUIDE.md)** - For comprehensive information about C# and .NET, including architecture, history, compilation process, and various application types, see our complete guide.

---

Calculator Console App is a simple command-line calculator built with C# (.NET 10.0) that performs basic arithmetic operations.

## Overview

This is a beginner-friendly console application that demonstrates fundamental C# concepts including:
- Top-level statements (C# 9+)
- Static classes and methods
- Exception handling (try-catch)
- String interpolation
- Nullable types
- Pattern matching (switch expressions)

## Features

- **Basic Operations**: Addition (+), Subtraction (-), Multiplication (*), Division (/)
- **Input Validation**: Validates numeric inputs and operator format
- **Error Handling**: Gracefully handles division by zero and invalid inputs
- **Interactive Loop**: Continuous operation until user types 'exit'
- **User-Friendly**: Clear prompts and formatted output

## Prerequisites

- .NET 10.0 SDK or later
- Any code editor or IDE (Visual Studio, VS Code, Rider, etc.)

## Getting Started

### Build the Application

```bash
dotnet build
```

### Run the Application

```bash
dotnet run
```

## Running Locally on macOS with C# Dev Kit

### Using the C# Dev Kit Extension

1. **Open the project in VS Code:**
   ```bash
   code /path/to/calculator-console-app
   ```

2. **The C# Dev Kit should automatically detect the project.** You'll see:
   - A solution explorer in the sidebar
   - IntelliSense support for C#
   - Debugging capabilities

3. **Start the application:**

   **Option A: Debug Mode (with breakpoints and debugging)**
   - Open `Program.cs` in the editor
   - Look for the **Run and Debug** icon in the left sidebar (or press `Ctrl+Shift+D`)
   - Click **"Run and Debug"** button
   - Select **"More C# options..."** from the available options
   - Select **"C#: Console App"** to start the application with debugging enabled
   - You can now set breakpoints and step through your code
   
   ⚠️ **Note on macOS:** When you start debugging, you may be prompted to enter your **password** or grant **developer tool access** to allow debugging. This is a security feature on macOS. Enter your password when prompted to proceed.

   **Option B: Run Mode (without debugging, faster startup)**
   - Open the integrated terminal in VS Code
   - Run the following command:
     ```bash
     dotnet watch run
     ```
   - The app will start faster without debugging overhead

### Using the Terminal

If you prefer running via terminal:

```bash
# Run with file watching enabled (restarts on code changes)
dotnet watch run

# Or run without file watching
dotnet run
```

## Usage

1. Start the application
2. Enter an expression in the format: `<number> <operator> <number>`
3. Examples:
   - `2 + 3` → Output: `2 + 3 = 5`
   - `10 - 4` → Output: `10 - 4 = 6`
   - `6 * 7` → Output: `6 * 7 = 42`
   - `15 / 3` → Output: `15 / 3 = 5`
4. Type `exit` to quit the application

## Project Structure

```
calculator-console-app/
├── Program.cs           # Main entry point with user interface
├── Calculator.cs         # CalcEngine class with calculation logic
└── calculator-console-app.csproj  # Project configuration
```

### Program.cs
- Contains the main console loop
- Handles user input and output
- Manages the overall flow of the application

### Calculator.cs
- Defines the `CalcEngine` static class
- Implements calculation methods: `Add()`, `Subtract()`, `Multiply()`, `Divide()`
- Main `Calculate()` method uses switch expressions for operator dispatch
- Throws `DivideByZeroException` for division by zero

## Example Run

```
Hello, World!
=== C# Calculator Console App ===
Operators: +, -, *, /
Type 'exit' to quit.

Enter expression (e.g. 2 + 3):
5 + 3
 5 + 3 = 8

Enter expression (e.g. 2 + 3):
10 / 2
 10 / 2 = 5

Enter expression (e.g. 2 + 3):
10 / 0
 Error: Cannot divide by zero.

Enter expression (e.g. 2 + 3):
exit
Goodbye!
```

## Error Handling

The application handles the following scenarios:

- **Invalid Format**: Requires exactly two numbers and one operator
- **Invalid Numbers**: Rejects non-numeric input
- **Invalid Operator**: Only accepts +, -, *, /
- **Division by Zero**: Throws a `DivideByZeroException` with a meaningful error message

## Key C# Concepts Demonstrated

| Concept | Location | Description |
|---------|----------|-------------|
| Top-level Statements | Program.cs | Code runs directly without Main method |
| Static Class | Calculator.cs | CalcEngine doesn't require instantiation |
| Exception Handling | Program.cs | try-catch block for DivideByZeroException |
| Nullable Types | Calculator.cs | `double?` return type for Calculate() |
| Pattern Matching | Calculator.cs | switch expression for operator dispatch |
| String Interpolation | Program.cs | `$"..."` for dynamic string formatting |
| TryParse | Program.cs | Safe number parsing without exceptions |

## Notes

- The app uses `double` type for calculations, allowing decimal arithmetic
- Input must follow the exact format: number, space, operator, space, number
- All calculations are performed on the `CalcEngine.Calculate()` method
- The application continues running until the user explicitly types 'exit'

## Future Enhancements

Potential improvements for learning purposes:
- Support for more operations (%, ^, square root, etc.)
- Calculator history/memory
- Support for parentheses and order of operations
- Multiple operations in a single expression
- Command-line argument support
