namespace DesignPatternsDemo.Patterns.Strategy
{
    public interface ISortStrategy
    {
        string Name { get; }
        void Sort(List<int> numbers);
    }

    public class BubbleSortStrategy : ISortStrategy
    {
        public string Name => "BubbleSort";

        public void Sort(List<int> numbers)
        {
            Console.WriteLine($"[{Name}] Sorting with O(n^2) bubble sort...");
            for (int i = 0; i < numbers.Count - 1; i++)
                for (int j = 0; j < numbers.Count - i - 1; j++)
                    if (numbers[j] > numbers[j + 1])
                        (numbers[j], numbers[j + 1]) = (numbers[j + 1], numbers[j]);
        }
    }

    public class QuickSortStrategy : ISortStrategy
    {
        public string Name => "QuickSort";

        public void Sort(List<int> numbers)
        {
            Console.WriteLine($"[{Name}] Sorting with O(n log n) quick sort...");
            numbers.Sort();
        }
    }

    public class InsertionSortStrategy : ISortStrategy
    {
        public string Name => "InsertionSort";

        public void Sort(List<int> numbers)
        {
            Console.WriteLine($"[{Name}] Sorting with O(n^2) insertion sort...");
            for (int i = 1; i < numbers.Count; i++)
            {
                int key = numbers[i];
                int j = i - 1;
                while (j >= 0 && numbers[j] > key)
                {
                    numbers[j + 1] = numbers[j];
                    j--;
                }
                numbers[j + 1] = key;
            }
        }
    }

    public class Sorter
    {
        private ISortStrategy _strategy;

        public Sorter(ISortStrategy strategy)
        {
            _strategy = strategy;
        }

        public void SetStrategy(ISortStrategy strategy)
        {
            _strategy = strategy;
        }

        public void Sort(List<int> numbers)
        {
            Console.WriteLine($"Using strategy: {_strategy.Name}");
            _strategy.Sort(numbers);
        }
    }
}
