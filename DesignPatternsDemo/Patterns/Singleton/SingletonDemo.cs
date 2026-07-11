namespace DesignPatternsDemo.Patterns.Singleton
{
    public static class SingletonDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Singleton Pattern ===\n");

            Console.WriteLine("--- Bad Singleton (Not Thread-Safe) ---");
            var bad1 = BadSingleton.GetInstance();
            var bad2 = BadSingleton.GetInstance();
            Console.WriteLine($"Same instance? {ReferenceEquals(bad1, bad2)}\n");

            Console.WriteLine("--- Good Singleton (Lazy + Thread-Safe) ---");
            var good1 = GoodSingleton.Instance;
            var good2 = GoodSingleton.Instance;
            Console.WriteLine($"Same instance? {ReferenceEquals(good1, good2)}\n");

            Console.WriteLine("Bad singleton race conditions can happen under concurrent access.");
            Console.WriteLine("Good singleton uses Lazy<T> for guaranteed thread-safety.\n");
        }
    }
}
