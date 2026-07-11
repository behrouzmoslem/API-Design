namespace DesignPatternsDemo.Patterns.Decorator
{
    public static class DecoratorDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Decorator Pattern ===\n");

            Console.WriteLine("--- Bad Decorator (Class Explosion) ---");
            var badCoffee = new BadCoffeeWithMilkAndSugarAndWhippedCream();
            Console.WriteLine($"{badCoffee.GetDescription()} = ${badCoffee.GetCost()}");
            Console.WriteLine("Every combination needs a new class: N toppings = 2^N classes!\n");

            Console.WriteLine("--- Good Decorator (Composable) ---");
            ICoffee coffee = new SimpleCoffee();
            Console.WriteLine($"{coffee.GetDescription()} = ${coffee.GetCost()}");

            coffee = new MilkDecorator(coffee);
            Console.WriteLine($"{coffee.GetDescription()} = ${coffee.GetCost()}");

            coffee = new SugarDecorator(coffee);
            Console.WriteLine($"{coffee.GetDescription()} = ${coffee.GetCost()}");

            coffee = new WhippedCreamDecorator(coffee);
            Console.WriteLine($"{coffee.GetDescription()} = ${coffee.GetCost()}");

            Console.WriteLine("\nDecorators are composable at runtime without class explosion.\n");
        }
    }
}
