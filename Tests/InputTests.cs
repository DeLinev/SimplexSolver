using SimplexMethodApp.Utilities;
using SimplexMethodApp.Validators;

namespace SimplexSolver.Tests;

public class InputTests
{
    [Theory]
    [InlineData("1", false)]
    [InlineData("2", true)]
    [InlineData("20", true)]
    [InlineData("21", false)]
    [InlineData("2.5", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void VariableCount_RequiresAnIntegerWithinInclusiveBounds(string? input, bool expected)
    {
        var validator = new PositiveIntegerAttribute(2, 20, "Invalid count");
        Assert.Equal(expected, validator.IsValid(input));
    }

    [Fact]
    public void ToSubscript_ConvertsEveryDigitOfAVariableIndex()
    {
        Assert.Equal("₂₀", SubscriptConverter.ToSubscript(20));
    }
}
