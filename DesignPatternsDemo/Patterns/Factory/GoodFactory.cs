namespace DesignPatternsDemo.Patterns.Factory
{
    public interface IVehicleFactory
    {
        Vehicle Create();
    }

    public class CarFactory : IVehicleFactory
    {
        public Vehicle Create() => new Car();
    }

    public class MotorcycleFactory : IVehicleFactory
    {
        public Vehicle Create() => new Motorcycle();
    }

    public class TruckFactory : IVehicleFactory
    {
        public Vehicle Create() => new Truck();
    }

    public static class VehicleFactory
    {
        private static readonly Dictionary<string, IVehicleFactory> _factories = new()
        {
            ["car"] = new CarFactory(),
            ["motorcycle"] = new MotorcycleFactory(),
            ["truck"] = new TruckFactory()
        };

        public static Vehicle Create(string type)
        {
            if (_factories.TryGetValue(type.ToLower(), out var factory))
                return factory.Create();

            throw new ArgumentException($"Unknown vehicle type: {type}. " +
                $"Available: {string.Join(", ", _factories.Keys)}");
        }

        public static void Register(string type, IVehicleFactory factory)
        {
            _factories[type.ToLower()] = factory;
        }
    }
}
