using System.Diagnostics.CodeAnalysis;
using System.Runtime.ExceptionServices;

namespace Repetition_Structure_demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int firstNumber = 0;
            int secondNumber = 0;
            while (true)
            {
                Console.WriteLine("Please enter a positive number:");
                firstNumber = int.Parse(Console.ReadLine());

                if (firstNumber <= 0)
                {
                    Console.WriteLine("You entered an invalid number.");
                }
                else
                {
                    break;
                }
            }
            
            for (int i = 1; i < 4; i++)
            {
                Console.WriteLine("Please enter another positiver number:");
                secondNumber = int.Parse(Console.ReadLine());

                if (secondNumber > 0)
                {
                    break;
                }
                else if (1 == 3)
                {
                    Console.WriteLine("You don't read good. Good bye!");
                    return;
                }
                else
                {
                    Console.WriteLine($"that's not funny you have {-i + 3} chances left");
                }
            }
            int sum = (firstNumber + secondNumber);
            Console.WriteLine($"The sum of {firstNumber} and {secondNumber} is {sum}");
        } //end of main
    }
}
