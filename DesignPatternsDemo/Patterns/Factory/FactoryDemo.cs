namespace DesignPatternsDemo.Patterns.Factory
{
    public static class FactoryDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Factory Pattern ===\n");

            Console.WriteLine("--- Bad Factory (Tight Coupling) ---");
            var badCar = BadFactory.CreateVehicle("car");
            badCar.Describe();
            Console.WriteLine("Adding a new vehicle means modifying BadFactory code.\n");

            Console.WriteLine("--- Good Factory (Open/Closed Principle) ---");
            var goodCar = VehicleFactory.Create("car");
            goodCar.Describe();

            var bike = VehicleFactory.Create("motorcycle");
            bike.Describe();

            var truck = VehicleFactory.Create("truck");
            truck.Describe();

            Console.WriteLine("\nNew vehicles can be registered without modifying existing code:");
            VehicleFactory.Register("bus", new BusFactory());
            var bus = VehicleFactory.Create("bus");
            bus.Describe();

            Console.WriteLine("\nFactory pattern enables loose coupling and easy extensibility.\n");
        }
    }

    public class Bus : Vehicle
    {
        public override string Name => "Bus";
        public override int Wheels => 6;
        public override void Describe() => Console.WriteLine($"I am a {Name} with {Wheels} wheels.");
    }

    public class BusFactory : IVehicleFactory
    {
        public Vehicle Create() => new Bus();
    }
}
