using System.IO.Enumeration;
using System.Security.Cryptography.X509Certificates;

namespace _10__Prime_Finder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                bool exit = false; // Sets the exit loop as false
                int numInput = 0; // Sets the variable numInput to a starting value of 0
                Console.WriteLine("Welcome to prime checker. " +
                    "\nWhat integer would you like to see if it is prime?"); // Greets the user and explains what to do
                try
                {
                    numInput = int.Parse(Console.ReadLine()); // Assigns the user input to the numInput variable as an int
                    Console.Clear(); // Clears the screen
                }
                catch (FormatException ex) // Catches any format exceptions
                {
                    Console.WriteLine(ex.Message + "\nPlease try again with a proper integer"); // Lets the user know what the error is
                    Console.ReadLine(); // Lets the user read the error message
                    Console.Clear(); // Clears the screen
                    continue; // Restarts the current loop
                }
                catch (OverflowException ex) // Catches any overflow exceptions
                {
                    Console.Write(ex.Message + "\nPlease try again with a proper integer"); // Lets the user know what the error is 
                    Console.ReadLine(); // Lets the user read the error messgae
                    Console.Clear(); // Clears the screen
                    continue; // Restarts the current loop
                }
                

                if (IsPrime(numInput) == true) // Checks to see if the function IsPrime comes back as true when numInout is run through as an argument
                {
                    Console.WriteLine($"The number {numInput} is prime."); // Lets the user know the number is prime
                    Console.ReadLine(); // Lets the user read the message
                    Console.Clear(); // Clears the screen
                    Exit(); // Runs the Exit function
                }
                else if (IsPrime(numInput) == false) // Checks to see in the function IsPrime comes back true when numInput is run through as an argument
                {
                    Console.WriteLine($"The number {numInput} is not prime."); // Lets the user know the number is not prime
                    Console.ReadLine(); // Lets the user read the message
                    Console.Clear(); // Clears the screen
                    Exit(); // Runs the exit function
                }
            }
        }

        // Function to find if a number is prime
        public static bool IsPrime(int num)
        {
            // Checks if the number is less than two as 1 and zero are not prime
            if (num < 2) return false;

            // Checks if the number is 2 or 3 as they are both prime
            if (num == 2 || num == 3) return true;

            // Checks if the number is even, since even numbers are not prime
            if (num % 2 == 0) return false;

            // Will check every odd integer between three and the square root of the number
            for (int i = 3; i * i < num; i += 2)
            {
                if (num % i == 0) return false;
            }

            // If the number passesd all other checks it is prime
            return true;
        }

        public static bool Exit()
        {
            while (true)
            {
                Console.WriteLine("would you like to check another number? Y/N"); // Asks the user if they want to do another number and shows them the potential correct responses
                string again = Console.ReadLine().ToUpper(); // Converts the user input to capital letters
                Console.Clear(); // Clears the console

                if (again == "Y") // Checks to see if the user input "Y" to play again
                {
                    Console.WriteLine("Very well. Let's begin again."); // Lets the user know we will start over
                    Console.ReadLine(); // Lets the user read the message
                    Console.Clear(); // Clears the screen
                    return true;
                }
                else if (again == "N") // Checks to see if the user input "N" to stop playing
                {
                    Console.WriteLine("Thank you for using Prime Checker. Have a nice day!!!"); // Gives the user an final message
                    Console.ReadLine(); // Lets the user read the message
                    Console.Clear(); // Clears the screenb
                    return false;
                }
                else if ((again != "Y") || (again != "N")) // Checks to see if the user inout any other possible answer
                {
                    Console.Clear(); // Clears the screen
                }
            }
        }
    }
}
