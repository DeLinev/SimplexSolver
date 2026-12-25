using SimplexMethodApp.Models;
using SimplexMethodApp.Models.Simplex;

namespace SimplexSolver.Tests;

public class MValueTests
{
    [Fact]
    public void Comparison_PrioritizesMThenComparesRegularTerms()
    {
        var penalty = new MValue(10_000, -1);
        Assert.True(penalty.IsNegative);
        Assert.True(penalty < new MValue(-10_000, 0));
        Assert.True(penalty > new MValue(9_999, -1));
        Assert.False(penalty.IsZero);
    }

    [Fact]
    public void Arithmetic_CombinesAndScalesBothTerms()
    {
        var a = new MValue(3, -2);
        var b = new MValue(2, 2);
        Assert.Equal(new MValue(5), a + b);
        Assert.Equal(new MValue(1, -4), a - b);
        Assert.Equal(new MValue(new Fraction(3, 2), -1), a / 2);
        Assert.Equal(new MValue(-6, 4), new Fraction(-2) * a);
        Assert.True((a + -a).IsZero);
    }

    [Theory]
    [InlineData(0, 1, "M")]
    [InlineData(0, -1, "-M")]
    [InlineData(0, 3, "3M")]
    [InlineData(5, 0, "5")]
    [InlineData(4, -2, "4 - 2M")]
    [InlineData(-1, 3, "-1 + 3M")]
    public void ToString_FormatsTableEntries(int regular, int coefficient, string expected)
    {
        Assert.Equal(expected, new MValue(regular, coefficient).ToString());
    }
}
