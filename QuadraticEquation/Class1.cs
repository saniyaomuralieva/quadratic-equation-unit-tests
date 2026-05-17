using System;

namespace QuadraticEquation;

public enum RootType
{
    NoRealRoots,
    OneRealRoot,
    TwoRealRoots
}

public class QuadraticRootsResult
{
    public RootType RootType { get; }
    public double[] Roots { get; }

    public QuadraticRootsResult(RootType rootType, double[] roots)
    {
        RootType = rootType;
        Roots = roots;
    }
}

public static class QuadraticEquationSolver
{
    public static QuadraticRootsResult CalculateRoots(double a, double b, double c)
    {
        if (a == 0)
        {
            throw new ArgumentException("Coefficient 'a' cannot be zero for a quadratic equation.");
        }

        double discriminant = b * b - 4 * a * c;

        if (discriminant < 0)
        {
            return new QuadraticRootsResult(RootType.NoRealRoots, Array.Empty<double>());
        }

        if (discriminant == 0)
        {
            double root = -b / (2 * a);
            return new QuadraticRootsResult(RootType.OneRealRoot, new[] { root });
        }

        double squareRootOfDiscriminant = Math.Sqrt(discriminant);

        double root1 = (-b - squareRootOfDiscriminant) / (2 * a);
        double root2 = (-b + squareRootOfDiscriminant) / (2 * a);

        return new QuadraticRootsResult(RootType.TwoRealRoots, new[] { root1, root2 });
    }
}