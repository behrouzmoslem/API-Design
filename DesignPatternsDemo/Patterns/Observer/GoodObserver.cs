namespace DesignPatternsDemo.Patterns.Observer
{
    public interface IObserver<T>
    {
        string Name { get; }
        void Update(T data);
    }

    public interface ISubject<T>
    {
        void Subscribe(IObserver<T> observer);
        void Unsubscribe(IObserver<T> observer);
        void Notify(T data);
    }

    public class StockTicker : ISubject<decimal>
    {
        private readonly List<IObserver<decimal>> _observers = new();
        private decimal _price;

        public decimal Price
        {
            get => _price;
            set
            {
                _price = value;
                Notify(_price);
            }
        }

        public void Subscribe(IObserver<decimal> observer)
        {
            _observers.Add(observer);
            Console.WriteLine($"[StockTicker] {observer.Name} subscribed.");
        }

        public void Unsubscribe(IObserver<decimal> observer)
        {
            _observers.Remove(observer);
            Console.WriteLine($"[StockTicker] {observer.Name} unsubscribed.");
        }

        public void Notify(decimal price)
        {
            foreach (var observer in _observers)
                observer.Update(price);
        }
    }

    public class EmailAlertObserver : IObserver<decimal>
    {
        public string Name => "EmailAlert";

        public void Update(decimal price)
        {
            Console.WriteLine($"[EmailAlert] Email: Price changed to ${price}");
        }
    }

    public class LogObserver : IObserver<decimal>
    {
        public string Name => "Logger";

        public void Update(decimal price)
        {
            Console.WriteLine($"[Logger] Log: Price is now ${price}");
        }
    }

    public class MobilePushObserver : IObserver<decimal>
    {
        public string Name => "MobilePush";

        public void Update(decimal price)
        {
            Console.WriteLine($"[MobilePush] Push: Price is now ${price}");
        }
    }
}
