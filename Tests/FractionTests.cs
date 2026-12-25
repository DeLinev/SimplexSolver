using SimplexMethodApp.Models;

namespace SimplexSolver.Tests;

public class FractionTests
{
    [Theory]
    [InlineData("  -12  ", -12, 1)]
    [InlineData("0", 0, 1)]
    [InlineData("6/-8", -3, 4)]
    [InlineData(" -8 / -6 ", 4, 3)]
    [InlineData("0.125", 1, 8)]
    [InlineData("-1,25", -5, 4)]
    public void TryParse_ReducesCoefficientsAndNormalizesSigns(string input, int numerator, int denominator)
    {
        Assert.True(Fraction.TryParse(input, out var result));
        Assert.Equal(numerator, result.Numerator);
        Assert.Equal(denominator, result.Denominator);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("abc")]
    [InlineData("1/0")]
    [InlineData("1/2/3")]
    [InlineData("/2")]
    [InlineData("3/")]
    [InlineData("1.2,3")]
    public void TryParse_RejectsInvalidCoefficients(string input)
    {
        Assert.False(Fraction.TryParse(input, out var result));
        Assert.Equal(Fraction.Zero, result);
    }

    [Fact]
    public void Arithmetic_ProducesReducedFractions()
    {
        var a = new Fraction(2, 3);
        var b = new Fraction(-1, 4);

        Assert.Equal(new Fraction(5, 12), a + b);
        Assert.Equal(new Fraction(11, 12), a - b);
        Assert.Equal(new Fraction(-1, 6), a * b);
        Assert.Equal(new Fraction(-8, 3), a / b);
        Assert.Equal("1/4", (-b).ToString());
        Assert.Equal(-0.25, b.ToDouble());
    }

    [Fact]
    public void DefaultValue_BehavesLikeZeroInAnUninitializedMatrix()
    {
        Fraction value = default;
        Assert.Equal(Fraction.Zero, value);
        Assert.Equal(Fraction.Zero.GetHashCode(), value.GetHashCode());
        Assert.Equal(Fraction.One, value + 1);
        Assert.Equal("0", value.ToString());
    }

    [Fact]
    public void CompareTo_OrdersFractionsWithDifferentDenominators()
    {
        var values = new Fraction[] { new(2, 3), new(-1, 2), new(3, 5), 0 };
        Array.Sort(values);
        Assert.Equal(new Fraction[] { new(-1, 2), 0, new(3, 5), new(2, 3) }, values);
        Assert.Equal(0, new Fraction(2, 3).CompareTo(new Fraction(4, 6)));
    }

    [Fact]
    public void Division_ByZeroThrows()
    {
        Assert.Throws<DivideByZeroException>(() => Fraction.One / Fraction.Zero);
    }
}
