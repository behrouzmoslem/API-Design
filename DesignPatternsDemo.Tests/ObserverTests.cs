using DesignPatternsDemo.Patterns.Observer;
using Xunit;

namespace DesignPatternsDemo.Tests.Observer;

public class ObserverTests
{
    [Fact]
    public void StockTicker_PriceChange_NotifiesSubscribers()
    {
        var ticker = new StockTicker();
        var observer = new TestObserver();
        ticker.Subscribe(observer);

        ticker.Price = 100m;

        Assert.Single(observer.ReceivedPrices);
        Assert.Equal(100m, observer.ReceivedPrices[0]);
    }

    [Fact]
    public void StockTicker_MultipleObservers_AllNotified()
    {
        var ticker = new StockTicker();
        var obs1 = new TestObserver();
        var obs2 = new TestObserver();
        ticker.Subscribe(obs1);
        ticker.Subscribe(obs2);

        ticker.Price = 50m;

        Assert.Single(obs1.ReceivedPrices);
        Assert.Single(obs2.ReceivedPrices);
    }

    [Fact]
    public void StockTicker_Unsubscribe_StopsNotification()
    {
        var ticker = new StockTicker();
        var observer = new TestObserver();
        ticker.Subscribe(observer);

        ticker.Price = 100m;
        ticker.Unsubscribe(observer);
        ticker.Price = 200m;

        Assert.Single(observer.ReceivedPrices);
        Assert.Equal(100m, observer.ReceivedPrices[0]);
    }

    [Fact]
    public void StockTicker_NoSubscribers_DoesNotThrow()
    {
        var ticker = new StockTicker();

        var exception = Record.Exception(() => ticker.Price = 99m);

        Assert.Null(exception);
    }

    [Fact]
    public void StockTicker_MultiplePriceChanges_TracksAll()
    {
        var ticker = new StockTicker();
        var observer = new TestObserver();
        ticker.Subscribe(observer);

        ticker.Price = 10m;
        ticker.Price = 20m;
        ticker.Price = 30m;

        Assert.Equal(3, observer.ReceivedPrices.Count);
        Assert.Equal(new List<decimal> { 10m, 20m, 30m }, observer.ReceivedPrices);
    }

    [Fact]
    public void EmailAlertObserver_Name_ReturnsCorrectName()
    {
        var observer = new EmailAlertObserver();

        Assert.Equal("EmailAlert", observer.Name);
    }

    [Fact]
    public void LogObserver_Name_ReturnsCorrectName()
    {
        var observer = new LogObserver();

        Assert.Equal("Logger", observer.Name);
    }

    [Fact]
    public void MobilePushObserver_Name_ReturnsCorrectName()
    {
        var observer = new MobilePushObserver();

        Assert.Equal("MobilePush", observer.Name);
    }

    private class TestObserver : Patterns.Observer.IObserver<decimal>
    {
        public string Name => "Test";
        public List<decimal> ReceivedPrices { get; } = new();

        public void Update(decimal data)
        {
            ReceivedPrices.Add(data);
        }
    }
}
