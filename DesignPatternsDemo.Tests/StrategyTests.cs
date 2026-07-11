using DesignPatternsDemo.Patterns.Strategy;
using Xunit;

namespace DesignPatternsDemo.Tests.Strategy;

public class StrategyTests
{
    private readonly List<int> _sampleData = new() { 5, 3, 8, 1, 9, 2, 7 };
    private readonly List<int> _expected = new() { 1, 2, 3, 5, 7, 8, 9 };

    [Fact]
    public void BubbleSort_SortsCorrectly()
    {
        var data = new List<int>(_sampleData);
        var strategy = new BubbleSortStrategy();

        strategy.Sort(data);

        Assert.Equal(_expected, data);
    }

    [Fact]
    public void QuickSort_SortsCorrectly()
    {
        var data = new List<int>(_sampleData);
        var strategy = new QuickSortStrategy();

        strategy.Sort(data);

        Assert.Equal(_expected, data);
    }

    [Fact]
    public void InsertionSort_SortsCorrectly()
    {
        var data = new List<int>(_sampleData);
        var strategy = new InsertionSortStrategy();

        strategy.Sort(data);

        Assert.Equal(_expected, data);
    }

    [Fact]
    public void Sorter_WithBubbleSort_SortsCorrectly()
    {
        var data = new List<int>(_sampleData);
        var sorter = new Sorter(new BubbleSortStrategy());

        sorter.Sort(data);

        Assert.Equal(_expected, data);
    }

    [Fact]
    public void Sorter_SetStrategy_ChangesBehavior()
    {
        var data1 = new List<int>(_sampleData);
        var data2 = new List<int>(_sampleData);
        var sorter = new Sorter(new BubbleSortStrategy());

        sorter.Sort(data1);
        sorter.SetStrategy(new QuickSortStrategy());
        sorter.Sort(data2);

        Assert.Equal(_expected, data1);
        Assert.Equal(_expected, data2);
    }

    [Theory]
    [InlineData("BubbleSort")]
    [InlineData("QuickSort")]
    [InlineData("InsertionSort")]
    public void AllStrategies_HaveCorrectName(string expectedName)
    {
        ISortStrategy strategy = expectedName switch
        {
            "BubbleSort" => new BubbleSortStrategy(),
            "QuickSort" => new QuickSortStrategy(),
            "InsertionSort" => new InsertionSortStrategy(),
            _ => throw new ArgumentException()
        };

        Assert.Equal(expectedName, strategy.Name);
    }

    [Fact]
    public void Sorter_EmptyList_DoesNotThrow()
    {
        var data = new List<int>();
        var sorter = new Sorter(new BubbleSortStrategy());

        var exception = Record.Exception(() => sorter.Sort(data));

        Assert.Null(exception);
        Assert.Empty(data);
    }

    [Fact]
    public void Sorter_SingleElement_DoesNotThrow()
    {
        var data = new List<int> { 42 };
        var sorter = new Sorter(new BubbleSortStrategy());

        sorter.Sort(data);

        Assert.Single(data);
        Assert.Equal(42, data[0]);
    }
}
