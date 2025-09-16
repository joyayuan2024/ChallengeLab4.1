// If number contains 3

// Write a method that checks if given number (positive integer) contains digit 3.
// Do not convert number to other type. Do not use built-in functions like Contains(), StartsWith(), etc.
//Expected input and output
//IfNumberContains3(7201432) → true IfNumberContains3(87501) → false

using System;
namespace Numbercheck
{
    public class DigitChecker
    {
        //method to check if a number contains digit 3
        public static bool IfNumberContains3(int number)
        {
            while (number > 0)
            {
                int digit = number % 10; //extract the last number

                if (digit == 3)
                {
                    return true;
                }
                number /= 10; //remove last digit
            }
            return false;

        }
    }
    class Program
    {
        public static int Main(string[] args)
        {
            Console.WriteLine("Please enter a positive integer: ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int number) && number > 0)
            {
                bool result = DigitChecker.IfNumberContains3(number);
                Console.WriteLine(result
                    ? $"The number {input} contains digit 3."
                    : $"The number {input} does not contain digit 3");
            }
            else
            {
                Console.WriteLine("Please enter a positive integer.");
            }
            return 0;
        }
    }
}