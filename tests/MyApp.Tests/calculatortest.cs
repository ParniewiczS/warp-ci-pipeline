using MyApp;

namespace MyApp.Tests;

public class CalculatorTests
{
    [Fact]
    public void Linear_ForFour_ReturnsEleven()
    {
        Assert.Equal(11, Calculator.Linear(4));
    }

    [Fact]
    public void Linear_ForMinusTwo_ReturnsMinusOne()
    {
        Assert.Equal(-1, Calculator.Linear(-2));
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(10, 23)]
    [InlineData(-1.5, 0)]
    public void Linear_ReturnsExpectedValue(double x, double expected)
    {
        Assert.Equal(expected, Calculator.Linear(x));
    }
}