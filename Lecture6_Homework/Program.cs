namespace Lecture6_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 1

            PrintTitle("Task 1");

            int[] scores = new int[3];

            for (int i = 0; i < scores.Length; i++)
            {
                scores[i] = ReadNumber($"Enter score {i + 1} (0-100): ");

                while (!IsValidScore(scores[i]))
                {
                    PrintColored("The score must be between 0 and 100.", ConsoleColor.Red);
                    scores[i] = ReadNumber($"Enter score {i + 1} (0-100): ");
                }
            }

            double average = CalculateAverage(scores);

            Console.WriteLine($"Average score: {average:F2}");
            Console.WriteLine($"Grade: {GetGrade(average)}");

            if (IsPassed(average))
            {
                PrintColored("Status: Passed", ConsoleColor.Green);
            }
            else
            {
                PrintColored("Status: Failed", ConsoleColor.Red);
            }

            bool IsValidScore(int score)
            {
                return score >= 0 && score <= 100;
            }

            #endregion

            #region Task 2

            PrintTitle("Task 2");

            int number = ReadNumber("Enter a whole number: ");

            Console.WriteLine($"Even or odd: {(IsEven(number) ? "Even" : "Odd")}");
            Console.WriteLine($"Is prime: {(IsPrime(number) ? "Yes" : "No")}");
            Console.WriteLine($"Is positive: {(IsPositive(number) ? "Yes" : "No")}");
            Console.WriteLine($"Digits count: {CountDigits(number)}");
            Console.WriteLine($"Reversed number: {ReverseNumber(number)}");

            bool IsPositive(int value)
            {
                return value > 0;
            }

            #endregion
        }

        #region Task 1 Methods

        static double CalculateAverage(int[] scores)
        {
            double sum = 0;

            foreach (int score in scores)
            {
                sum += score;
            }

            return sum / scores.Length;
        }

        static string GetGrade(double score)
        {
            if (score >= 91)
            {
                return "A";
            }
            else if (score >= 81)
            {
                return "B";
            }
            else if (score >= 71)
            {
                return "C";
            }
            else if (score >= 61)
            {
                return "D";
            }
            else if (score >= 51)
            {
                return "E";
            }
            else
            {
                return "F";
            }
        }

        static bool IsPassed(double score)
        {
            return score >= 51;
        }

        #endregion

        #region Task 2 Methods

        static bool IsEven(int number)
        {
            return number % 2 == 0;
        }

        static bool IsPrime(int number)
        {
            if (number < 2)
            {
                return false;
            }

            for (int i = 2; i <= number / i; i++)
            {
                if (number % i == 0)
                {
                    return false;
                }
            }

            return true;
        }

        static int CountDigits(int number)
        {
            int count = 0;

            do
            {
                count++;
                number /= 10;
            }
            while (number != 0);

            return count;
        }

        static string ReverseNumber(int number)
        {
            string digits = number.ToString().Replace("-", "");
            string reversed = "";

            for (int i = digits.Length - 1; i >= 0; i--)
            {
                reversed += digits[i];
            }

            if (number < 0)
            {
                reversed = "-" + reversed;
            }

            return reversed;
        }

        #endregion

        #region Helper Methods

        static int ReadNumber(string message)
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

        static void PrintTitle(string title)
        {
            Console.WriteLine();
            PrintColored($"========== {title} ==========", ConsoleColor.Cyan);
        }

        static void PrintColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        #endregion
    }
}
