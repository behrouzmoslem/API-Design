using DesignPatternsDemo.Patterns.Singleton;
using DesignPatternsDemo.Patterns.Factory;
using DesignPatternsDemo.Patterns.Strategy;
using DesignPatternsDemo.Patterns.Observer;
using DesignPatternsDemo.Patterns.Decorator;
using DesignPatternsDemo.Patterns.Adapter;

namespace DesignPatternsDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("   Design Patterns Demo (.NET 9)");
            Console.WriteLine("========================================\n");

            SingletonDemo.Run();
            FactoryDemo.Run();
            StrategyDemo.Run();
            ObserverDemo.Run();
            DecoratorDemo.Run();
            AdapterDemo.Run();

            Console.WriteLine("========================================");
            Console.WriteLine("   All patterns demonstrated!");
            Console.WriteLine("========================================");
        }
    }
}
