namespace DesignPatternsDemo.Patterns.Strategy
{
    public static class StrategyDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Strategy Pattern ===\n");

            var numbers = new List<int> { 5, 3, 8, 1, 9, 2, 7 };

            Console.WriteLine("--- Bad Strategy (Hardcoded Algorithms) ---");
            var badSorter = new BadSorter();
            var nums1 = new List<int>(numbers);
            badSorter.Sort(nums1, "bubble");
            Console.WriteLine($"Result: [{string.Join(", ", nums1)}]");
            Console.WriteLine("Adding merge sort means modifying BadSorter class.\n");

            Console.WriteLine("--- Good Strategy (Swappable Algorithms) ---");
            var sorter = new Sorter(new BubbleSortStrategy());
            var nums2 = new List<int>(numbers);
            sorter.Sort(nums2);
            Console.WriteLine($"Result: [{string.Join(", ", nums2)}]\n");

            sorter.SetStrategy(new QuickSortStrategy());
            var nums3 = new List<int>(numbers);
            sorter.Sort(nums3);
            Console.WriteLine($"Result: [{string.Join(", ", nums3)}]\n");

            sorter.SetStrategy(new InsertionSortStrategy());
            var nums4 = new List<int>(numbers);
            sorter.Sort(nums4);
            Console.WriteLine($"Result: [{string.Join(", ", nums4)}]\n");

            Console.WriteLine("New strategies can be added without modifying existing code.\n");
        }
    }
}
