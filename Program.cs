class Program
{
    public static void Main(string[] args)
    {
        int[] elements = { 4, 2, 7, 4, 2, 4, 9, 7, 2, 5, 3, 3, 2, 5, 1 };

        foreach (int element in elements)
        {
            Console.Write($"{element} ");
        }
        Console.WriteLine();

        Dictionary<int, int> counts = new Dictionary<int, int>();

        foreach (int element in elements)
        {
            if (counts.ContainsKey(element))
            {
                counts[element]++;
            }
            else
            {
                counts[element] = 1;
            }
        }

        Console.WriteLine("Frequency of all elements of array:");

        foreach (var pair in counts)
        {
            if (pair.Value == 1)
            {
                Console.WriteLine($"{pair.Key} occurs {pair.Value} time");
            }
            else 
            {
                Console.WriteLine($"{pair.Key} occurs {pair.Value} times");
            }
        }
    }
}
