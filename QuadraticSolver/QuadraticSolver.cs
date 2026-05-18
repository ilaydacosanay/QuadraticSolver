namespace QuadraticSolver;

/// <summary>
/// Represents the result of solving a quadratic equation ax² + bx + c = 0
/// </summary>
public class QuadraticResult
{
    public int RootCount { get; init; }
    public double? Root1 { get; init; }
    public double? Root2 { get; init; }

    public static QuadraticResult NoRealRoots() =>
        new() { RootCount = 0 };

    public static QuadraticResult OneRoot(double root) =>
        new() { RootCount = 1, Root1 = root };

    public static QuadraticResult TwoRoots(double root1, double root2) =>
        new() { RootCount = 2, Root1 = root1, Root2 = root2 };
}

/// <summary>
/// Solves quadratic equations of the form ax² + bx + c = 0
/// </summary>
public class QuadraticEquationSolver
{
    /// <summary>
    /// Solves the quadratic equation ax² + bx + c = 0
    /// </summary>
    /// <param name="a">Coefficient of x²</param>
    /// <param name="b">Coefficient of x</param>
    /// <param name="c">Constant term</param>
    /// <returns>A QuadraticResult containing the number of roots and their values</returns>
    /// <exception cref="ArgumentException">Thrown when a = 0 (not a quadratic equation)</exception>
    public QuadraticResult Solve(double a, double b, double c)
    {
        if (a == 0)
            throw new ArgumentException("Coefficient 'a' cannot be zero. This is not a quadratic equation.", nameof(a));

        double discriminant = b * b - 4 * a * c;

        if (discriminant < 0)
            return QuadraticResult.NoRealRoots();

        if (discriminant == 0)
        {
            double root = -b / (2 * a);
            return QuadraticResult.OneRoot(root);
        }

        // discriminant > 0
        double sqrtD = Math.Sqrt(discriminant);
        double root1 = (-b + sqrtD) / (2 * a);
        double root2 = (-b - sqrtD) / (2 * a);
        return QuadraticResult.TwoRoots(root1, root2);
    }

    /// <summary>
    /// Calculates the discriminant: b² - 4ac
    /// </summary>
    public double Discriminant(double a, double b, double c) => b * b - 4 * a * c;
}
