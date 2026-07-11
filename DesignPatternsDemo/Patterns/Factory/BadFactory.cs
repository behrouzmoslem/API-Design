namespace DesignPatternsDemo.Patterns.Factory
{
    public abstract class Vehicle
    {
        public abstract string Name { get; }
        public abstract int Wheels { get; }
        public abstract void Describe();
    }

    public class Car : Vehicle
    {
        public override string Name => "Car";
        public override int Wheels => 4;
        public override void Describe() => Console.WriteLine($"I am a {Name} with {Wheels} wheels.");
    }

    public class Motorcycle : Vehicle
    {
        public override string Name => "Motorcycle";
        public override int Wheels => 2;
        public override void Describe() => Console.WriteLine($"I am a {Name} with {Wheels} wheels.");
    }

    public class Truck : Vehicle
    {
        public override string Name => "Truck";
        public override int Wheels => 6;
        public override void Describe() => Console.WriteLine($"I am a {Name} with {Wheels} wheels.");
    }

    public class BadFactory
    {
        public static Vehicle CreateVehicle(string type)
        {
            // Tight coupling: switch/case violates Open/Closed Principle
            return type.ToLower() switch
            {
                "car" => new Car(),
                "motorcycle" => new Motorcycle(),
                "truck" => new Truck(),
                _ => throw new ArgumentException($"Unknown vehicle type: {type}")
            };
        }
    }
}
