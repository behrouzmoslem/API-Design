namespace DesignPatternsDemo.Patterns.Observer
{
    public class BadStockTicker
    {
        public decimal Price { get; private set; }
        public Action<BadStockTicker>? OnPriceChanged { get; set; }

        public BadStockTicker(decimal initialPrice)
        {
            Price = initialPrice;
        }

        public void SetPrice(decimal price)
        {
            Price = price;
            OnPriceChanged?.Invoke(this);
        }
    }

    public class BadEmailAlert
    {
        public void HandlePriceChanged(BadStockTicker ticker)
        {
            Console.WriteLine($"[BadEmailAlert] Email: Price changed to ${ticker.Price}");
        }
    }

    public class BadLogger
    {
        public void HandlePriceChanged(BadStockTicker ticker)
        {
            Console.WriteLine($"[BadLogger] Log: Price is now ${ticker.Price}");
        }
    }
}
