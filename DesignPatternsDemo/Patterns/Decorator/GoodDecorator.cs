namespace DesignPatternsDemo.Patterns.Decorator
{
    public interface ICoffee
    {
        string GetDescription();
        decimal GetCost();
    }

    public class SimpleCoffee : ICoffee
    {
        public string GetDescription() => "Simple coffee";
        public decimal GetCost() => 5.00m;
    }

    public abstract class CoffeeDecorator : ICoffee
    {
        protected readonly ICoffee _coffee;

        protected CoffeeDecorator(ICoffee coffee)
        {
            _coffee = coffee;
        }

        public virtual string GetDescription() => _coffee.GetDescription();
        public virtual decimal GetCost() => _coffee.GetCost();
    }

    public class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription() => _coffee.GetDescription() + " + milk";
        public override decimal GetCost() => _coffee.GetCost() + 1.50m;
    }

    public class SugarDecorator : CoffeeDecorator
    {
        public SugarDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription() => _coffee.GetDescription() + " + sugar";
        public override decimal GetCost() => _coffee.GetCost() + 0.50m;
    }

    public class WhippedCreamDecorator : CoffeeDecorator
    {
        public WhippedCreamDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription() => _coffee.GetDescription() + " + whipped cream";
        public override decimal GetCost() => _coffee.GetCost() + 2.00m;
    }
}
