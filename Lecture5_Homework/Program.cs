namespace Lecture5_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 1

            PrintTitle("Task 1");

            int[] firstArray = { 1, 2, 3 };
            int[] secondArray = { 4, 5, 6 };
            int[] resultArray = new int[firstArray.Length + secondArray.Length];

            for (int i = 0; i < firstArray.Length; i++)
            {
                resultArray[i] = firstArray[i];
            }

            for (int i = 0; i < secondArray.Length; i++)
            {
                resultArray[firstArray.Length + i] = secondArray[i];
            }

            Console.WriteLine($"First array: [{string.Join(", ", firstArray)}]");
            Console.WriteLine($"Second array: [{string.Join(", ", secondArray)}]");
            PrintColored($"Result array: [{string.Join(", ", resultArray)}]", ConsoleColor.Green);

            #endregion

            #region Task 2

            PrintTitle("Task 2");

            int[] numbers = { 3, 5, -4, 8, 11, 1, -1, 6 };
            int[][] pairs = new int[0][];

            Console.WriteLine($"Array: [{string.Join(", ", numbers)}]");
            int targetSum = ReadNumber("Enter the target sum: ");

            for (int i = 0; i < numbers.Length; i++)
            {
                for (int j = i + 1; j < numbers.Length; j++)
                {
                    if (numbers[i] + numbers[j] == targetSum)
                    {
                        Array.Resize(ref pairs, pairs.Length + 1);
                        pairs[pairs.Length - 1] = new int[] { numbers[i], numbers[j] };
                    }
                }
            }

            if (pairs.Length == 0)
            {
                PrintColored("No pairs found.", ConsoleColor.Red);
            }
            else
            {
                PrintColored($"Pairs found: {pairs.Length}", ConsoleColor.Green);

                foreach (int[] pair in pairs)
                {
                    Console.WriteLine($"[{pair[0]}, {pair[1]}]");
                }
            }

            #endregion

            #region Methods

            int ReadNumber(string message)
            {
                int value;
                Console.Write(message);

                while (!int.TryParse(Console.ReadLine(), out value))
                {
                    PrintColored("Invalid input, please enter a whole number.", ConsoleColor.Red);
                    Console.Write(message);
                }

                return value;
            }

            void PrintTitle(string title)
            {
                Console.WriteLine();
                PrintColored($"========== {title} ==========", ConsoleColor.Cyan);
            }

            void PrintColored(string text, ConsoleColor color)
            {
                Console.ForegroundColor = color;
                Console.WriteLine(text);
                Console.ResetColor();
            }

            #endregion
        }
    }
}
