namespace DesignPatternsDemo.Patterns.Singleton
{
    public class BadSingleton
    {
        private static BadSingleton? _instance;

        public static BadSingleton GetInstance()
        {
            if (_instance == null)
                _instance = new BadSingleton();

            return _instance;
        }

        private BadSingleton() { }

        public void DoWork()
        {
            Console.WriteLine($"[BadSingleton] HashCode: {GetHashCode()}");
        }
    }
}
