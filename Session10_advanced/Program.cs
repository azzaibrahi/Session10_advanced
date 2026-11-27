using System.Collections;

namespace Session10_advanced;

internal static class Program
{
    private static void Main()
    {
        Task1OptimizedBubbleSort();
        Console.WriteLine();
        Task2GenericRange();
        Console.WriteLine();
        Task3ReverseArrayList();
        Console.WriteLine();
        Task4EvenNumbers();
        Console.WriteLine();
        Task5FixedSizeList();
        Console.WriteLine();
        Task6FirstNonRepeatedCharacter();
    }

    // ==================== Task 1: Optimized Bubble Sort ====================

    /// <summary>
    /// Optimisation 1: a 'swapped' flag stops the sort after the first pass with no swaps (already sorted -> O(n)).
    /// Optimisation 2: every pass puts the largest remaining item in its final place, so the inner loop shortens
    /// by one each time instead of always scanning the whole array.
    /// Worst and average cases remain O(n^2); the best case becomes O(n) instead of O(n^2).
    /// A further possible improvement is remembering the last swap index and skipping the whole sorted tail.
    /// </summary>
    private static int OptimizedBubbleSort<T>(T[] items) where T : IComparable<T>
    {
        var passes = 0;

        for (var end = items.Length - 1; end > 0; end--)
        {
            var swapped = false;
            passes++;

            for (var i = 0; i < end; i++)
            {
                if (items[i].CompareTo(items[i + 1]) > 0)
                {
                    (items[i], items[i + 1]) = (items[i + 1], items[i]);
                    swapped = true;
                }
            }

            if (!swapped)
            {
                break; // no swaps => the array is sorted, no need for the remaining passes
            }
        }

        return passes;
    }

    private static void Task1OptimizedBubbleSort()
    {
        Console.WriteLine("===== Task 1: Optimized Bubble Sort =====");
        Console.WriteLine("Optimisation: swapped flag for early exit + shrinking inner loop (best case O(n)).");

        var numbers = new[] { 64, 34, 25, 12, 22, 11, 90 };
        var unsortedPasses = OptimizedBubbleSort(numbers);
        Console.WriteLine($"Sorted int[]:     [{string.Join(", ", numbers)}]   (passes: {unsortedPasses})");

        var sortedAlready = new[] { 1, 2, 3, 4, 5, 6, 7 };
        var earlyExitPasses = OptimizedBubbleSort(sortedAlready);
        Console.WriteLine($"Already sorted:   [{string.Join(", ", sortedAlready)}]   (passes: {earlyExitPasses})");
        Console.WriteLine($"Early exit worked: {earlyExitPasses == 1} (one pass, no swaps)");

        var words = new[] { "banana", "apple", "cherry", "apple" };
        OptimizedBubbleSort(words);
        Console.WriteLine($"Sorted string[]:  [{string.Join(", ", words)}]   (generic T : IComparable<T>)");
    }

    // ==================== Task 2: Generic Range<T> ====================

    /// <summary>A range from Min to Max inclusive. Length() uses numeric subtraction, so T must be numeric there.</summary>
    public class Range<T> where T : IComparable<T>
    {
        public Range(T min, T max)
        {
            if (min.CompareTo(max) > 0)
            {
                throw new ArgumentException("Minimum value cannot be greater than maximum value.");
            }

            Min = min;
            Max = max;
        }

        public T Min { get; }
        public T Max { get; }

        public bool IsInRange(T value) =>
            value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;

        /// <summary>Dynamic subtraction keeps the IComparable&lt;T&gt; constraint while supporting numeric types.</summary>
        public T Length() => (dynamic)Max - (dynamic)Min;
    }

    private static void Task2GenericRange()
    {
        Console.WriteLine("===== Task 2: Generic Range<T> =====");

        var intRange = new Range<int>(5, 15);
        Console.WriteLine($"Range: [{intRange.Min}, {intRange.Max}]");
        Console.WriteLine($"IsInRange(10): {intRange.IsInRange(10)}");
        Console.WriteLine($"IsInRange(20): {intRange.IsInRange(20)}");
        Console.WriteLine($"Length(): {intRange.Length()}");

        var doubleRange = new Range<double>(1.5, 6.25);
        Console.WriteLine($"Range<double>: [{doubleRange.Min}, {doubleRange.Max}]");
        Console.WriteLine($"IsInRange(2.0): {doubleRange.IsInRange(2.0)}, Length(): {doubleRange.Length()}");
    }

    // ==================== Task 3: Reverse ArrayList in-place ====================

    /// <summary>Two pointers, swapping in the same ArrayList. No built-in Reverse, no new list.</summary>
    private static void ReverseInPlace(ArrayList list)
    {
        var left = 0;
        var right = list.Count - 1;

        while (left < right)
        {
            (list[left], list[right]) = (list[right], list[left]);
            left++;
            right--;
        }
    }

    private static void Task3ReverseArrayList()
    {
        Console.WriteLine("===== Task 3: Reverse ArrayList in-place =====");

        var list = new ArrayList { "A", 2, "C", 4, "E" };
        Console.WriteLine($"Before: [{string.Join(", ", list.Cast<object>())}]");
        ReverseInPlace(list);
        Console.WriteLine($"After:  [{string.Join(", ", list.Cast<object>())}]");
    }

    // ==================== Task 4: Even numbers only ====================

    private static List<int> GetEvenNumbers(IEnumerable<int> numbers) =>
        numbers.Where(n => n % 2 == 0).ToList();

    private static void Task4EvenNumbers()
    {
        Console.WriteLine("===== Task 4: Even numbers only =====");

        var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, -2, 0 };
        var evens = GetEvenNumbers(numbers);
        Console.WriteLine($"Input:  [{string.Join(", ", numbers)}]");
        Console.WriteLine($"Evens:  [{string.Join(", ", evens)}]");
        Console.WriteLine($"Original list untouched: {numbers.Count} items");
    }

    // ==================== Task 5: FixedSizeList<T> ====================

    public class FixedSizeList<T>
    {
        private readonly T[] _items;

        public FixedSizeList(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero.");
            }

            _items = new T[capacity];
        }

        public int Capacity => _items.Length;
        public int Count { get; private set; }

        public void Add(T item)
        {
            if (Count == _items.Length)
            {
                throw new InvalidOperationException(
                    $"Cannot add more elements: the list is already full (capacity {Capacity}).");
            }

            _items[Count++] = item;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index), $"Index {index} is invalid. Valid indices are 0 to {Count - 1}.");
            }

            return _items[index];
        }
    }

    private static void Task5FixedSizeList()
    {
        Console.WriteLine("===== Task 5: FixedSizeList<T> =====");

        var list = new FixedSizeList<string>(3);
        list.Add("first");
        list.Add("second");
        list.Add("third");

        Console.WriteLine($"Capacity: {list.Capacity}, Count: {list.Count}");
        Console.WriteLine($"Get(0): {list.Get(0)}, Get(2): {list.Get(2)}");

        try
        {
            list.Add("fourth");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Add overflow -> {ex.Message}");
        }

        try
        {
            list.Get(5);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Invalid index -> {ex.Message}");
        }
    }

    // ==================== Task 6: First non-repeated character ====================

    /// <summary>Counts each character once, then returns the index of the first with count 1, or -1.</summary>
    private static int FirstNonRepeatedCharacterIndex(string text)
    {
        var counts = new Dictionary<char, int>();

        foreach (var character in text)
        {
            counts[character] = counts.TryGetValue(character, out var count) ? count + 1 : 1;
        }

        for (var i = 0; i < text.Length; i++)
        {
            if (counts[text[i]] == 1)
            {
                return i;
            }
        }

        return -1;
    }

    private static void Task6FirstNonRepeatedCharacter()
    {
        Console.WriteLine("===== Task 6: First non-repeated character =====");

        foreach (var text in new[] { "aabbcdd", "swiss", "aabb", "Programming" })
        {
            var index = FirstNonRepeatedCharacterIndex(text);
            var character = index >= 0 ? text[index].ToString() : "none";
            Console.WriteLine($"\"{text}\" -> index {index} (character: {character})");
        }
    }
}
