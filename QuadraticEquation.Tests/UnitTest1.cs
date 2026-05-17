using System;
using Xunit;
using QuadraticEquation;

namespace QuadraticEquation.Tests;

public class QuadraticEquationSolverTests
{
    [Fact]
    public void CalculateRoots_WhenDiscriminantIsNegative_ReturnsNoRealRoots()
    {
        double a = 1;
        double b = 2;
        double c = 5;

        QuadraticRootsResult result = QuadraticEquationSolver.CalculateRoots(a, b, c);

        Assert.Equal(RootType.NoRealRoots, result.RootType);
        Assert.Empty(result.Roots);
    }

    [Fact]
    public void CalculateRoots_WhenDiscriminantIsZero_ReturnsOneRealRoot()
    {
        double a = 1;
        double b = -2;
        double c = 1;

        QuadraticRootsResult result = QuadraticEquationSolver.CalculateRoots(a, b, c);

        Assert.Equal(RootType.OneRealRoot, result.RootType);
        Assert.Single(result.Roots);
        Assert.Equal(1, result.Roots[0]);
    }

    [Fact]
    public void CalculateRoots_WhenDiscriminantIsPositive_ReturnsTwoRealRoots()
    {
        double a = 1;
        double b = -5;
        double c = 6;

        QuadraticRootsResult result = QuadraticEquationSolver.CalculateRoots(a, b, c);

        Assert.Equal(RootType.TwoRealRoots, result.RootType);
        Assert.Equal(2, result.Roots.Length);
        Assert.Contains(2, result.Roots);
        Assert.Contains(3, result.Roots);
    }

    [Theory]
    [InlineData(1, -5, 6, 2, 3)]
    [InlineData(1, -3, 2, 1, 2)]
    [InlineData(1, 0, -4, -2, 2)]
    [InlineData(2, -10, 12, 2, 3)]
    public void CalculateRoots_ForDifferentEquationsWithTwoRoots_ReturnsExpectedRoots(
        double a,
        double b,
        double c,
        double expectedRoot1,
        double expectedRoot2)
    {
        QuadraticRootsResult result = QuadraticEquationSolver.CalculateRoots(a, b, c);

        Assert.Equal(RootType.TwoRealRoots, result.RootType);
        Assert.Equal(2, result.Roots.Length);
        Assert.Contains(expectedRoot1, result.Roots);
        Assert.Contains(expectedRoot2, result.Roots);
    }

    [Theory]
    [InlineData(1, 2, 5)]
    [InlineData(2, 4, 10)]
    [InlineData(5, 1, 1)]
    public void CalculateRoots_ForDifferentEquationsWithNoRealRoots_ReturnsEmptyRoots(
        double a,
        double b,
        double c)
    {
        QuadraticRootsResult result = QuadraticEquationSolver.CalculateRoots(a, b, c);

        Assert.Equal(RootType.NoRealRoots, result.RootType);
        Assert.Empty(result.Roots);
    }

    [Theory]
    [InlineData(1, -2, 1, 1)]
    [InlineData(1, 4, 4, -2)]
    [InlineData(4, -4, 1, 0.5)]
    public void CalculateRoots_ForDifferentEquationsWithOneRealRoot_ReturnsExpectedRoot(
        double a,
        double b,
        double c,
        double expectedRoot)
    {
        QuadraticRootsResult result = QuadraticEquationSolver.CalculateRoots(a, b, c);

        Assert.Equal(RootType.OneRealRoot, result.RootType);
        double root = Assert.Single(result.Roots);
        Assert.Equal(expectedRoot, root);
    }

    [Fact]
    public void CalculateRoots_WhenAIsZero_ThrowsArgumentException()
    {
        double a = 0;
        double b = 2;
        double c = 1;

        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => QuadraticEquationSolver.CalculateRoots(a, b, c));

        Assert.Contains("cannot be zero", exception.Message);
    }
}