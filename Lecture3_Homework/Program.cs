namespace Lecture3_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 1 - Voting Eligibility

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========== Task 1 ==========");
            Console.ResetColor();

            Console.Write("Enter the voter's age: ");
            int voterAge = int.Parse(Console.ReadLine());

            if (voterAge >= 18)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Congratulations! You are eligible to vote.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Sorry, you are not eligible to vote yet.");
            }
            Console.ResetColor();
            Console.WriteLine();

            #endregion

            #region Task 2 - Largest of Three Numbers

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========== Task 2 ==========");
            Console.ResetColor();

            Console.Write("Enter the 1st number: ");
            int firstNumber = int.Parse(Console.ReadLine());

            Console.Write("Enter the 2nd number: ");
            int secondNumber = int.Parse(Console.ReadLine());

            Console.Write("Enter the 3rd number: ");
            int thirdNumber = int.Parse(Console.ReadLine());

            Console.ForegroundColor = ConsoleColor.Yellow;
            if (firstNumber >= secondNumber && firstNumber >= thirdNumber)
            {
                Console.WriteLine("The 1st number is the greatest among the three numbers.");
            }
            else if (secondNumber >= firstNumber && secondNumber >= thirdNumber)
            {
                Console.WriteLine("The 2nd number is the greatest among the three numbers.");
            }
            else
            {
                Console.WriteLine("The 3rd number is the greatest among the three numbers.");
            }
            Console.ResetColor();
            Console.WriteLine();

            #endregion

            #region Task 3 - Sum of Two Numbers (Tripled if Equal)

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========== Task 3 ==========");
            Console.ResetColor();

            Console.Write("Enter the first integer: ");
            int firstInteger = int.Parse(Console.ReadLine());

            Console.Write("Enter the second integer: ");
            int secondInteger = int.Parse(Console.ReadLine());

            int result = firstInteger + secondInteger;

            if (firstInteger == secondInteger)
            {
                result = result * 3;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Result: " + result);
            Console.ResetColor();

            #endregion

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
