# Quadratic Equation Solver — Unit Test Exercise

Solves equations of the form **ax² + bx + c = 0** and includes a full XUnit test suite.

## Project Structure

```
QuadraticSolver/
├── QuadraticSolver/               # Library (main logic)
│   └── QuadraticSolver.cs
├── QuadraticSolver.Tests/         # XUnit test project
│   └── QuadraticEquationSolverTests.cs
└── QuadraticSolver.sln
```

## How to Run

```bash
# Run all tests
dotnet test

# Run with verbose output
dotnet test --logger "console;verbosity=detailed"
```

## Test Cases Covered

| Group | Scenario | XUnit Feature |
|-------|----------|--------------|
| 1 | No real roots (D < 0) | `[Fact]` + `[Theory]` |
| 2 | One real root (D = 0) | `[Theory] [InlineData]` |
| 3 | Two real roots (D > 0) | `[Theory] [InlineData]` |
| 4 | Discriminant value | `Assert.Equal` with precision |
| 5 | Roots satisfy equation | Mathematical verification |
| 6 | Edge cases & exceptions | `Assert.Throws`, `Record.Exception` |

## Git Setup

```bash
git init
git add .
git commit -m "Initial commit: QuadraticSolver + XUnit tests"
git remote add origin https://github.com/YOUR_USERNAME/QuadraticSolver.git
git push -u origin main
```
