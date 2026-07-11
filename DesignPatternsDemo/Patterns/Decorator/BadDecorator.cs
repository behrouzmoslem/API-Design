namespace DesignPatternsDemo.Patterns.Decorator
{
    public class BadCoffee
    {
        public virtual string GetDescription() => "Simple coffee";
        public virtual decimal GetCost() => 5.00m;
    }

    public class BadCoffeeWithMilk : BadCoffee
    {
        public override string GetDescription() => base.GetDescription() + " + milk";
        public override decimal GetCost() => base.GetCost() + 1.50m;
    }

    public class BadCoffeeWithMilkAndSugar : BadCoffeeWithMilk
    {
        public override string GetDescription() => base.GetDescription() + " + sugar";
        public override decimal GetCost() => base.GetCost() + 0.50m;
    }

    public class BadCoffeeWithMilkAndSugarAndWhippedCream : BadCoffeeWithMilkAndSugar
    {
        public override string GetDescription() => base.GetDescription() + " + whipped cream";
        public override decimal GetCost() => base.GetCost() + 2.00m;
    }
}
