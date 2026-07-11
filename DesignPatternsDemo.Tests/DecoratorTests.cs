using DesignPatternsDemo.Patterns.Decorator;
using Xunit;

namespace DesignPatternsDemo.Tests.Decorator;

public class DecoratorTests
{
    [Fact]
    public void SimpleCoffee_Cost_Is5()
    {
        var coffee = new SimpleCoffee();

        Assert.Equal(5.00m, coffee.GetCost());
    }

    [Fact]
    public void SimpleCoffee_Description_IsCorrect()
    {
        var coffee = new SimpleCoffee();

        Assert.Equal("Simple coffee", coffee.GetDescription());
    }

    [Fact]
    public void MilkDecorator_Adds1_50()
    {
        var coffee = new MilkDecorator(new SimpleCoffee());

        Assert.Equal(6.50m, coffee.GetCost());
    }

    [Fact]
    public void MilkDecorator_AppendsDescription()
    {
        var coffee = new MilkDecorator(new SimpleCoffee());

        Assert.Equal("Simple coffee + milk", coffee.GetDescription());
    }

    [Fact]
    public void SugarDecorator_Adds0_50()
    {
        var coffee = new SugarDecorator(new SimpleCoffee());

        Assert.Equal(5.50m, coffee.GetCost());
    }

    [Fact]
    public void WhippedCreamDecorator_Adds2()
    {
        var coffee = new WhippedCreamDecorator(new SimpleCoffee());

        Assert.Equal(7.00m, coffee.GetCost());
    }

    [Fact]
    public void MultipleDecorators_StackCosts()
    {
        var coffee = new WhippedCreamDecorator(
            new SugarDecorator(
                new MilkDecorator(
                    new SimpleCoffee())));

        Assert.Equal(9.00m, coffee.GetCost());
    }

    [Fact]
    public void MultipleDecorators_StackDescriptions()
    {
        var coffee = new WhippedCreamDecorator(
            new SugarDecorator(
                new MilkDecorator(
                    new SimpleCoffee())));

        Assert.Equal("Simple coffee + milk + sugar + whipped cream", coffee.GetDescription());
    }

    [Fact]
    public void SameDecoratorTwice_Stacks()
    {
        var coffee = new MilkDecorator(new MilkDecorator(new SimpleCoffee()));

        Assert.Equal(8.00m, coffee.GetCost());
        Assert.Equal("Simple coffee + milk + milk", coffee.GetDescription());
    }
}
