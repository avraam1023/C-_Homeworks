namespace Lecture4_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 1

            //მეთოდები ვიცი და ვეცადე ცოტათი დამეხვეწა კოდი
            PrintTitle("Task 1");

            int number = ReadNumber("Enter a number: ");

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{number} * {i} = {number * i}");
            }

            #endregion

            #region Task 2

            PrintTitle("Task 2");

            int limit = ReadNumber("Enter the limit: ");
            int sum = 0;

            for (int i = 1; i <= limit; i++)
            {
                if (i % 2 == 0)
                {
                    sum += i;
                }
            }

            Console.WriteLine($"Sum of even numbers up to {limit}: {sum}");

            #endregion

            #region Task 3

            //ოდნავ გავართულე
            PrintTitle("Task 3");

            int min = 1;
            int max = ReadNumber("Choose the maximum number (10-1000): ");

            while (max < 10 || max > 1000)
            {
                PrintColored("The number must be between 10 and 1000.", ConsoleColor.Red);
                max = ReadNumber("Choose the maximum number (10-1000): ");
            }

            Random random = new Random();
            int secretNumber = random.Next(min, max + 1);
            int closeDistance = max / 10;
            int guess = 0;
            int attempts = 0;

            while (guess != secretNumber)
            {
                guess = ReadNumber($"Guess the number ({min}-{max}): ");

                if (guess < min || guess > max)
                {
                    PrintColored($"Please stay between {min} and {max}.", ConsoleColor.Red);
                    continue;
                }

                attempts++;

                if (guess != secretNumber && Math.Abs(secretNumber - guess) <= closeDistance)
                {
                    PrintColored("Very close!", ConsoleColor.Yellow);
                }

                if (guess < secretNumber)
                {
                    Console.WriteLine("Too low, try again.");
                }
                else if (guess > secretNumber)
                {
                    Console.WriteLine("Too high, try again.");
                }
            }

            PrintColored($"Congratulations! You guessed it in {attempts} attempts.", ConsoleColor.Green);

            #endregion



            //ცალკე რეგიონში გადავიტანე მეთოდები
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
