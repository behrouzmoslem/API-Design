namespace DesignPatternsDemo.Patterns.Strategy
{
    public class BadSorter
    {
        public void Sort(List<int> numbers, string algorithm)
        {
            // Violates Open/Closed: every new algorithm requires modifying this class
            switch (algorithm.ToLower())
            {
                case "bubble":
                    BubbleSort(numbers);
                    break;
                case "quick":
                    QuickSort(numbers);
                    break;
                default:
                    throw new ArgumentException($"Unknown algorithm: {algorithm}");
            }
        }

        private void BubbleSort(List<int> numbers)
        {
            Console.WriteLine("[BubbleSort] Sorting with O(n^2) bubble sort...");
            for (int i = 0; i < numbers.Count - 1; i++)
                for (int j = 0; j < numbers.Count - i - 1; j++)
                    if (numbers[j] > numbers[j + 1])
                        (numbers[j], numbers[j + 1]) = (numbers[j + 1], numbers[j]);
        }

        private void QuickSort(List<int> numbers)
        {
            Console.WriteLine("[QuickSort] Sorting with O(n log n) quick sort...");
            numbers.Sort();
        }
    }
}
