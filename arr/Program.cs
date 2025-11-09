namespace arr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("numbers of even, not even and unique elements");

            int[] array = { 1, 2, 3, 4, 5, 2, 3, 6, 7, 8, 8, 9, 10 };

            // Подсчет четных и нечетных
            int even = array.Count(x => x % 2 == 0);
            int noteven= array.Count(x => x % 2 != 0);

            // Подсчет уникальных элементов
            int unique = array.Distinct().Count();

            // Вывод результатов
            Console.WriteLine($"ARR: [{string.Join("arr ", array)}]");
            Console.WriteLine($"number of even: {even}");
            Console.WriteLine($"number of not even: {noteven}");
            Console.WriteLine($"number of unique: {unique}");




            Console.WriteLine("Counting elements less than a given value");

            Console.Write("Enter the threshold value: ");
            int threshold = int.Parse(Console.ReadLine());

            int countLessThan = array.Count(x => x < threshold);

            Console.WriteLine($"arr: [{string.Join(", ", array)}]");
            Console.WriteLine($"number of elements is less {threshold}: {countLessThan}");

            var lessElements = array.Where(x => x < threshold).ToArray();
            Console.WriteLine($"Elements are smaller {threshold}: [{string.Join(", ", lessElements)}]");






            Console.WriteLine("Enter the numbers in the sequence separated by spaces.:");
            int[] sequence = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();


            Console.WriteLine("Enter array elements separated by spaces:");
            int[] array1 = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();


            if (sequence.Length > array.Length)
            {
                Console.WriteLine("The sequence is longer than the array");
                return;
            }

            int count = 0;
            for (int i = 0; i <= array.Length - sequence.Length; i++)
            {
                bool match = true;
                for (int j = 0; j < sequence.Length; j++)
                {
                    if (array[i + j] != sequence[j])
                    {
                        match = false;
                        break;
                    }
                }
                if (match) count++;
            }

            Console.WriteLine($"\arr: [{string.Join("arr  ", array)}]");
            Console.WriteLine($"Subsequence: [{string.Join(", ", sequence)}]");
            Console.WriteLine($"number of repetitions: {count}");
        }
    }
}
