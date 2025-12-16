using System.ComponentModel.Design;

namespace _04__Leap_Year
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Obtain the year from the user to be determined
            Console.WriteLine("Let's find out what is and isn't a leap year and why.");
            Console.WriteLine("Enter year here:");
            int year = int.Parse(Console.ReadLine());

            if (year < 0)
            {
                Console.WriteLine("Invalid data entered. Please try again.");
                Console.ReadLine(); //Give user time to read message and acknowledge
                return;
            }

            if (!(year % 4 == 0)) //Getting rid of any year that isnt divisbible by 4
            {
                Console.WriteLine();
                Console.WriteLine($"The year {year} is not a leap year becuase it is not divisible by 4 with no remainder.");
            }
            else if ((year % 4 == 0) && (year % 100 == 0) && !(year % 400 == 0)) //determing if the number is divisble by 4 and 100 but not 400
            {
                Console.WriteLine();
                Console.WriteLine($"The year {year} is not a leap year because it is divisble by 4 and 100, but not divisible by 400 with no remainder");
            }
            else if (((year % 4 == 0) && (year % 100 == 0) && (year % 400 == 0)) || (year % 4 == 0)) //determining if the number is divisble byt 4 & 100 & 400 OR just 4 
            {
                Console.WriteLine();
                Console.WriteLine($"The year {year} IS A LEAP YEAR!!");
            }
        }
    }
}
