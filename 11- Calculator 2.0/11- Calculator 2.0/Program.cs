using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;

namespace _11__Calculator_2._0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                bool exit = false; // Sets the exit loop to false
                char again = ' '; // Sets the initial starting value for again(Used in exit)
                int choice = 0; // Sets default value to 0
                int numOne = 0; // Sets default value to 0
                int numTwo = 0; // Sets default value to 0
                choice = NumberCollect("Welcome to Calculator 2.0!!!\nWould you like to:\n1) Add\n2) Subtract\n3) Multiply\n4) Divide\n5) Exponent\n6) End"); // Assigns the user input to choice
               
                if (choice == 1)  // Choice for addition
                {
                    numOne = NumberCollect("Additiion\nPlease enter your first number:"); // Asks the user for the first number ans assigns it to numOne
                    numTwo = NumberCollect($"Please enter the number to be added to {numOne}:"); // Asks the user for the second number and assigns it to numTwo
                    Console.WriteLine($"The value of {numOne} + {numTwo} is {Addition(numOne, numTwo)}."); // Tells the user what numbers they entered, the function they used and the result
                    Console.ReadLine(); // Lets the user read
                    Console.Clear(); // Clears the console
                    exit = true; // Sets the exit loop to true
                }
                else if (choice == 2) // Choice for subtractions
                {
                    numOne = NumberCollect("Subtraction\nPlease enter your first number:"); // Asks the user for the first number and assigns it to numOne
                    numTwo = NumberCollect($"Please enter the number you wish to subtract from {numOne}:"); // Asks the user for the second number and assigns it to numTwo
                    Console.WriteLine($"The value of {numOne} - {numTwo} is {Subtraction(numOne, numTwo)}."); // Tells the user what numbers they entered, the function they useer and the result
                    Console.ReadLine(); // lets the user read
                    Console.Clear(); // Clears the console
                    exit = true; // Sets the exit loop to true
                }
                else if (choice == 3) // Choice for Multiplication
                {
                    numOne = NumberCollect("Multiplication\nPlease enter your first number:"); // Asks the user for the first number and assigns it to numOne
                    numTwo = NumberCollect($"Multiplication\nPlease enter the number you wish to multiply {numOne} by:"); // Asks the user for the second number and assigns it to numTwo
                    Console.WriteLine($"The value of {numOne} * {numTwo} is {Multiplication(numOne, numTwo)}."); // Tells the user what numbers they entered, the function they used and the result
                    Console.ReadLine(); // Lets the user read
                    Console.Clear(); // Clears the console
                    exit = true; // Sets the exit loop to true
                }
                else if (choice == 4) // Choice for division
                {
                    numOne = NumberCollect("Division\nPlease enter your first number here:"); // Asks the user for the first number and assigns it to numOne
                    numTwo = NumberCollect($"Division\nPlease enter the number you wish to divide {numOne} by"); // Asks the user for the second number and assigns it to numTwo
                    Console.WriteLine($"The value of {numOne} / {numTwo} is {Remainder(Division(numOne, numTwo))}."); // Tells the user what numbers they entered, the function they used and the result
                    Console.ReadLine(); // Lets the user read
                    Console.Clear(); // Clears the console
                    exit = true; // Sets the exit loop to true
                }
                else if (choice == 5) // Choice for an exponent
                {
                    numOne = NumberCollect("Exponent\nPlease enter your first number:"); // Asks the user for the first number and assigns it to numOne
                    numTwo = NumberCollect($"Exponent\nPlease enter the number you wish to use as an exponent for {numOne}"); // Asks the user for the second number and assigns it to numTwo
                    Console.WriteLine($"The value of {numOne} ^{numTwo} is {Exponent(numOne, numTwo)}."); // Tells the user what numbers they entered, the function they used and the result
                    Console.ReadLine(); // Lets the user read
                    Console.Clear(); // Clears the console
                    exit = true; // Sets the exit loop to true
                }
                else if (choice == 6) // Checks to see if the user wants to exit
                {
                    exit = true; // Sets the exit loop to true
                }
                else // If the user inputs a number that does not correlate with a proper response
                {
                    Console.WriteLine($"Sorry. {choice} is not a valid answer. Please try again."); // Outputs a message to the user
                    Console.ReadLine(); // Lets the user read
                    Console.Clear(); // Clears the console
                    continue; // Restarts the primry while loop if a valid input was not entered
                }

                while (exit) // Exit screen
                {
                    Console.WriteLine("Would you like do another pair of numbers? Y/N"); // Predsents the user with the two options
                    try
                    {
                        again = char.Parse(Console.ReadLine().ToUpper()); // Converts user input to capital and assigns it to again
                        Console.Clear();
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine(ex.Message + "Please enter a valid choice");
                        Console.ReadLine();
                        Console.Clear();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message + "Please enter a valid choice");
                        Console.ReadLine();
                        Console.Clear();
                    }

                    if (again == 'Y') // If the user wants to play again
                    {
                        exit = false; // Exits the exit loop
                        break;
                    }
                    else if (again == 'N') // If the user does not want to play again
                    {
                        return; // Terminates the program
                    }
                    else
                    {
                        continue; // Restarts the loop if a valid inout was not provided
                    }
                }
            }
        }
        static int NumberCollect(string userMessage) // Displays a string that was input and collects and returns an int
        {
            while (true)
            {
                int response = 0; // Sets default value of response to 0
                Console.WriteLine($"{userMessage}"); // Displays the string argument entered from when this function was called
                try
                {
                    response = int.Parse(Console.ReadLine()); // Assigns user inout to response after trying to parse it to an int
                    Console.Clear(); // Clears the console
                    return response; // Returns the user response
                }
                catch (FormatException ex) // Catches format exceptions
                {
                    Console.WriteLine(ex.Message + "Please enter a valid choice");
                    Console.ReadLine();
                    Console.Clear();
                }
                catch (OverflowException ex) // Castches overflow exceptions
                {
                    Console.WriteLine(ex.Message + "Please enter a valid choice");
                    Console.ReadLine();
                    Console.Clear();
                }
                catch (Exception ex) // Catches all unexpected exceptions
                {
                    Console.WriteLine(ex.Message + "Please enter a valid choice");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        static int Addition(int x, int y) // Function for addition, with two ints as parameters, x and y.
        {
            return x + y; // Returns the value of x + y
        }

        static int Subtraction(int x, int y) // Function for addition with two ints as parameters, x and y
        {
            return x - y; // Returns the value of x - y
        }

        static int Multiplication(int x, int y) // function for multiplications with two ints as parameters, x and y
        {
            int z = 0; // Sets z with a default value of z
            for (int i = 0; i < y; i++) // will continue to run until i >= y
            {
                z = Addition(z, x); // x is added to z, then x is added to the new value of z, until i >= y
            }
            return z; // Returns the value of z when the loop is complete
        }

        static int[] Division(int x, int y) // Function for division with two its as parameters, x and y
        {
            int originalX = x; // assigns the value of x to originalX (needed for calculation later)
            int remainder = 0; // Sets the default remainder value to 0
            int result = 0; // Sets the default result value to 0
            int[] array = new int[2]; // Initializes an int array with a length of 2
            for (int i = 0; x >= 0; i++) // WIll continue to loop until x < 0
            {
                x = Subtraction(x, y); // Subtracts y from x, assigns that new value to x, then does it over again until the loop finishes
                result = i; // Assigns the current i value to result
            }
            remainder = Addition(x, y); // Because with this loop it will continue until x < 0, this adds y back to x one last time giving an accurate remainder
            array[0] = result; // Assings the result to array location 0
            array[1] = remainder; // Assigns the remainder to array location 1
            return array; // Returns the whole array
        }

        static string Remainder(int[] array) // Function the returns a string after tkaing an array as a parameter
        {
            if (array[1] == 0) // Checks to see if the value assigned to array[1] is 0
            {
                return $"{array[0]}"; // Returns a string to display the result of division
            }
            else // If array[1] does not = 0
            {
                return $"{array[0]} R{array[1]}"; // Returns a string to display the result of division showing any remainder
            }
        }

        static int Exponent(int x, int y) // Function for exponents that takes two ints as parameters, x and y
        {
            int z = x; // Sets the value of z to x
            for (int i = 1; i < y; i++) // Will continue the loop until i >= y, y is the exponent and therefore how many times the loop will repeat
            {
                z = Multiplication(z, x); // Multiplies z by x, then assigns that new value to z, and repeats
            }
            return z; // Returns the value of z
        }
    }
}
