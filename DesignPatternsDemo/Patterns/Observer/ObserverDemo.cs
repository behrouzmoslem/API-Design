namespace DesignPatternsDemo.Patterns.Observer
{
    public static class ObserverDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Observer Pattern ===\n");

            Console.WriteLine("--- Bad Observer (Tight Coupling via Delegates) ---");
            var badTicker = new BadStockTicker(100m);
            var badEmail = new BadEmailAlert();
            var badLogger = new BadLogger();
            badTicker.OnPriceChanged += badEmail.HandlePriceChanged;
            badTicker.OnPriceChanged += badLogger.HandlePriceChanged;
            badTicker.SetPrice(105m);
            Console.WriteLine("Adding mobile push requires modifying BadStockTicker.\n");

            Console.WriteLine("--- Good Observer (Loose Coupling via Interface) ---");
            var ticker = new StockTicker();
            var emailAlert = new EmailAlertObserver();
            var logger = new LogObserver();
            var mobilePush = new MobilePushObserver();

            ticker.Subscribe(emailAlert);
            ticker.Subscribe(logger);
            ticker.Subscribe(mobilePush);

            Console.WriteLine();
            ticker.Price = 105m;

            Console.WriteLine();
            ticker.Unsubscribe(logger);

            Console.WriteLine();
            ticker.Price = 110m;

            Console.WriteLine("\nNew observers can be added without modifying the subject.\n");
        }
    }
}
