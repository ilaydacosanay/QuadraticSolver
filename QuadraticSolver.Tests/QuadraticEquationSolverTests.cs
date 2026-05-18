using Xunit;
using QuadraticSolver;

namespace QuadraticSolver.Tests;

/// <summary>
/// Unit tests for QuadraticEquationSolver.
/// Covers: no real roots, one real root, two real roots,
/// edge cases, and invalid input.
/// 
/// Naming convention: MethodName_StateUnderTest_ExpectedBehavior
/// </summary>
public class QuadraticEquationSolverTests
{
    private readonly QuadraticEquationSolver _solver = new();

    // =========================================================
    // GROUP 1: No Real Roots (discriminant < 0)
    // =========================================================

    [Fact]
    public void Solve_NegativeDiscriminant_ReturnsNoRealRoots()
    {
        // Arrange: x² + x + 1 = 0  →  D = 1 - 4 = -3
        // Act
        var result = _solver.Solve(1, 1, 1);

        // Assert
        Assert.Equal(0, result.RootCount);
        Assert.Null(result.Root1);
        Assert.Null(result.Root2);
    }

    [Theory]
    [InlineData(1,  0,  1)]    // x² + 1 = 0          → D = -4
    [InlineData(1,  1,  1)]    // x² + x + 1 = 0      → D = -3
    [InlineData(2,  2,  5)]    // 2x² + 2x + 5 = 0    → D = -36
    [InlineData(3, -1,  2)]    // 3x² - x + 2 = 0     → D = -23
    [InlineData(1,  0, 10)]    // x² + 10 = 0          → D = -40
    public void Solve_VariousNegativeDiscriminants_ReturnsZeroRoots(double a, double b, double c)
    {
        // Act
        var result = _solver.Solve(a, b, c);

        // Assert
        Assert.Equal(0, result.RootCount);
    }

    // =========================================================
    // GROUP 2: Exactly One Real Root (discriminant == 0)
    // =========================================================

    [Fact]
    public void Solve_ZeroDiscriminant_ReturnsOneRoot()
    {
        // Arrange: x² - 2x + 1 = 0  →  (x-1)² = 0  →  root = 1
        var result = _solver.Solve(1, -2, 1);

        // Assert
        Assert.Equal(1, result.RootCount);
        Assert.NotNull(result.Root1);
        Assert.Equal(1.0, result.Root1!.Value, precision: 10);
    }

    [Theory]
    [InlineData(1,  -2,  1,  1.0)]    // (x-1)²  = 0
    [InlineData(1,   2,  1, -1.0)]    // (x+1)²  = 0
    [InlineData(4,   4,  1, -0.5)]    // (2x+1)² = 0
    [InlineData(1,   0,  0,  0.0)]    // x²      = 0
    [InlineData(9, -12,  4,  2.0/3)]  // (3x-2)² = 0
    public void Solve_ZeroDiscriminant_ReturnsCorrectSingleRoot(
        double a, double b, double c, double expectedRoot)
    {
        // Act
        var result = _solver.Solve(a, b, c);

        // Assert
        Assert.Equal(1, result.RootCount);
        Assert.NotNull(result.Root1);
        Assert.Equal(expectedRoot, result.Root1!.Value, precision: 10);
        Assert.Null(result.Root2);
    }

    // =========================================================
    // GROUP 3: Two Real Roots (discriminant > 0)
    // =========================================================

    [Fact]
    public void Solve_PositiveDiscriminant_ReturnsTwoRoots()
    {
        // Arrange: x² - 5x + 6 = 0  →  (x-2)(x-3) = 0
        var result = _solver.Solve(1, -5, 6);

        // Assert
        Assert.Equal(2, result.RootCount);
        Assert.NotNull(result.Root1);
        Assert.NotNull(result.Root2);

        // Order-independent check using Contains
        var roots = new[] { result.Root1!.Value, result.Root2!.Value };
        Assert.Contains(2.0, roots);
        Assert.Contains(3.0, roots);
    }

    [Theory]
    [InlineData(1, -5,  6,  3.0,  2.0)]   // (x-3)(x-2) = 0
    [InlineData(1, -1, -6,  3.0, -2.0)]   // (x-3)(x+2) = 0
    [InlineData(1,  0, -4,  2.0, -2.0)]   // x² - 4 = 0
    [InlineData(2, -6,  4,  2.0,  1.0)]   // 2(x-2)(x-1) = 0
    [InlineData(1, -3, -4,  4.0, -1.0)]   // (x-4)(x+1) = 0
    public void Solve_PositiveDiscriminant_ReturnsCorrectTwoRoots(
        double a, double b, double c, double expectedRoot1, double expectedRoot2)
    {
        // Act
        var result = _solver.Solve(a, b, c);

        // Assert
        Assert.Equal(2, result.RootCount);
        Assert.NotNull(result.Root1);
        Assert.NotNull(result.Root2);

        var roots = new[] { result.Root1!.Value, result.Root2!.Value };
        Assert.Contains(expectedRoot1, roots.Select(r => Math.Round(r, 10)));
        Assert.Contains(expectedRoot2, roots.Select(r => Math.Round(r, 10)));
    }

    // =========================================================
    // GROUP 4: Discriminant Value Verification
    // =========================================================

    [Theory]
    [InlineData(1,  0,  1, -4)]   // D = 0 - 4 = -4
    [InlineData(1, -2,  1,  0)]   // D = 4 - 4 = 0
    [InlineData(1, -5,  6,  1)]   // D = 25 - 24 = 1
    [InlineData(1,  0, -9, 36)]   // D = 0 + 36 = 36
    public void Discriminant_GivenCoefficients_ReturnsCorrectValue(
        double a, double b, double c, double expected)
    {
        var disc = _solver.Discriminant(a, b, c);
        Assert.Equal(expected, disc, precision: 10);
    }

    // =========================================================
    // GROUP 5: Roots Satisfy the Original Equation
    // =========================================================

    [Theory]
    [InlineData(1, -5,  6)]
    [InlineData(2, -3, -2)]
    [InlineData(3,  7,  2)]
    [InlineData(1,  0, -9)]
    public void Solve_TwoRoots_RootsSatisfyEquation(double a, double b, double c)
    {
        // Act
        var result = _solver.Solve(a, b, c);

        // Assert – both roots must satisfy ax² + bx + c ≈ 0
        Assert.Equal(2, result.RootCount);
        double r1 = result.Root1!.Value;
        double r2 = result.Root2!.Value;

        double check1 = a * r1 * r1 + b * r1 + c;
        double check2 = a * r2 * r2 + b * r2 + c;

        Assert.Equal(0.0, check1, precision: 10);
        Assert.Equal(0.0, check2, precision: 10);
    }

    [Theory]
    [InlineData(1, -2, 1)]    // double root at 1
    [InlineData(4,  4, 1)]    // double root at -0.5
    public void Solve_OneRoot_RootSatisfiesEquation(double a, double b, double c)
    {
        var result = _solver.Solve(a, b, c);

        Assert.Equal(1, result.RootCount);
        double r = result.Root1!.Value;
        double check = a * r * r + b * r + c;

        Assert.Equal(0.0, check, precision: 10);
    }

    // =========================================================
    // GROUP 6: Edge Cases & Error Handling
    // =========================================================

    [Fact]
    public void Solve_CoefficientAIsZero_ThrowsArgumentException()
    {
        // a = 0 means it's not a quadratic equation
        Assert.Throws<ArgumentException>(() => _solver.Solve(0, 2, 1));
    }

    [Fact]
    public void Solve_LargeCoefficients_DoesNotThrow()
    {
        // Should handle large values without overflow exception
        var ex = Record.Exception(() => _solver.Solve(1e10, -2e10, 1e10));
        Assert.Null(ex);
    }

    [Theory]
    [InlineData( 1, -5,  6, 2)]   // two real roots
    [InlineData( 1, -2,  1, 1)]   // one real root
    [InlineData( 1,  1,  1, 0)]   // no real roots
    public void Solve_RootCount_MatchesExpected(double a, double b, double c, int expectedCount)
    {
        var result = _solver.Solve(a, b, c);
        Assert.Equal(expectedCount, result.RootCount);
    }

    [Fact]
    public void Solve_NegativeLeadingCoefficient_TwoRoots()
    {
        // -x² + 5x - 6 = 0  →  same roots as x² - 5x + 6 = 0
        var result = _solver.Solve(-1, 5, -6);

        Assert.Equal(2, result.RootCount);
        var roots = new[] { result.Root1!.Value, result.Root2!.Value };
        Assert.Contains(2.0, roots.Select(r => Math.Round(r, 10)));
        Assert.Contains(3.0, roots.Select(r => Math.Round(r, 10)));
    }

    [Fact]
    public void Solve_BIsZero_SymmetricRoots()
    {
        // x² - 9 = 0  →  roots are ±3  (symmetric around 0)
        var result = _solver.Solve(1, 0, -9);

        Assert.Equal(2, result.RootCount);
        double r1 = result.Root1!.Value;
        double r2 = result.Root2!.Value;

        Assert.Equal(0.0, r1 + r2, precision: 10);   // sum of symmetric roots = 0
        Assert.Equal(3.0, Math.Abs(r1), precision: 10);
    }
}
