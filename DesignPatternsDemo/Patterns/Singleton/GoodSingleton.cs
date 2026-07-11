namespace DesignPatternsDemo.Patterns.Singleton
{
    public sealed class GoodSingleton
    {
        private static readonly Lazy<GoodSingleton> _lazy = new(() => new GoodSingleton());

        public static GoodSingleton Instance => _lazy.Value;

        private GoodSingleton() { }

        public void DoWork()
        {
            Console.WriteLine($"[GoodSingleton] HashCode: {GetHashCode()}");
        }
    }
}
