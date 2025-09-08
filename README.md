# C# Lesson: Arithmetic Operations

This repository contains a simple C# console application demonstrating basic arithmetic operations:

1. **Calculate the arithmetic mean** of two numbers.  
2. **Input three numbers** from the user and display their **sum** and **product**.

---

## Overview

The project consists of a console application in C# where:

- Two integers (`num1`, `num2`) are declared, and their arithmetic mean is calculated.
- The user is asked to input three numbers: `n1`, `n2`, `n3`.
- The **sum** and **product** of these numbers are calculated and displayed.

---

## Example Code (from `Program.cs`):

```csharp
// Task 1: Calculate the arithmetic mean of two numbers
int num1 = 8;
int num2 = 12;
int arithmeticMean = (num1 + num2) / 2;
Console.WriteLine($"Arithmetic mean: {arithmeticMean}");

// Task 2: Enter three numbers and display the sum and product of these numbers
Console.WriteLine("Enter three numbers:");
int n1 = int.TryParse(Console.ReadLine(), out int a) ? a : 0;
int n2 = int.TryParse(Console.ReadLine(), out int b) ? b : 0;
int n3 = int.TryParse(Console.ReadLine(), out int c) ? c : 0;

int sumOfThree = n1 + n2 + n3;
int productOfThree = n1 * n2 * n3;

Console.WriteLine($"Sum: {sumOfThree}");
Console.WriteLine($"Product: {productOfThree}");

Console.ReadKey();
```

---

## Data Types Used

- `int`: for integers, including average, sum, and product calculations.
- `string` (inside `Console.ReadLine()`): for user input.
- `bool` (result of `TryParse`): for checking if conversion was successful.

---

## How to Run

1. **Clone the repository**:
   ```bash
   git clone https://github.com/NikitaVakarenko/ArithmeticOperations.git
   ```

2. **Navigate to the project folder**:
   ```bash
   cd ArithmeticOperations
   ```

3. **Open the solution** (`.sln`) in Visual Studio or any IDE that supports C#.

4. **Run the application**:
   - In Visual Studio: press `F5` or select `Debug → Start Debugging`.
   - Or via command line: `dotnet run` (if the project is configured for .NET Core).

---

## Expected Output

1. The program will display the arithmetic mean of two predefined numbers, for example:
   ```
   Arithmetic mean: 10
   ```

2. Then it will ask the user to enter three numbers. After input, for example:
   ```
   2
   3
   4
   ```
   It will output:
   ```
   Sum: 9
   Product: 24
   ```

---

## Project Goals

- Learn to work with **arithmetic operators** (`+`, `*`, `/`).
- Practice user input with `Console.ReadLine()` and safe parsing with `int.TryParse`.
- Understand how to display output to the user.

---

## Possible Improvements

- Add re-entry prompt on invalid input instead of defaulting to 0.
- Create separate methods for average, sum, and product.
- Add exception handling.

---

## License

No specific license — use as a learning example.
