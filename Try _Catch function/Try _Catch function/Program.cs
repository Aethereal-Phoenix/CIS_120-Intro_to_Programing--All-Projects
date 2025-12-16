using System;
using System.Linq.Expressions;

namespace Try__Catch_function
{
    internal class Program
    {
        static void Main(string[] args) // Main is simply a test for the function
                                        // This would not be included in the final version to be copied and pasted into other programs
        {
            Console.WriteLine("Enter an integer:"); // Ask the user for an input 
            string userInput = Console.ReadLine();  // Collect user input to a variable (For the test it can be changed to anything

            if (ExceptionsCheck<int>(userInput)) // Calls the ExceptionsCheck<> function to validate the input is the correct type it should be
                                                 // <> Lets me choose the variable type at the time of the function call, when i call for it
            {
                int convUserInput = int.Parse(userInput);  // Takes the input for userInout and assigns it to convUserInput so that it can be used as an int later
                Console.WriteLine("Valid integer input!"); // This line would be anything needed to allow the code to move forward
            }
            else
            {
                Console.WriteLine("Invalid input."); // This line would be anything i need to allow the user to re-enter their input until valid
            }
        }

        /// <summary>
        ///
        /// Allows the user to run any type of variable type through to allow it to be validated.
        /// The user when they call this function will enter their variable type in the <> and then the variable nasme in the ()
        /// The variable must always be collected as a string, and then converted to the appropiate variable type after, outside of this function
        /// If the argument is able to be converted to the correct variable type the function will return as true
        /// Otherwise it will return false and display an exception message
        ///
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input"></param>
        /// <returns></returns>
        static bool ExceptionsCheck<T>(string input) // Start of function ExceptionsCheck
        {
            bool success;
            try
            {
                if (typeof(T) == typeof(int)) // Check if it T was declared as an int when the function is called
                {
                    // TryParse returns true if input is a valid integer
                    if (!(success = int.TryParse(input, out _))) // TryParse is a bool check, returning true if input can be parsed to an int
                    // We use _ because we do not know the result, and do not care for this function
                    // If success is false then we will enter the rest of the check
                    {
                        try
                        {
                            int test = int.Parse(input); // Forces an attempted conversion so we get an exception that can be displayed to the user
                                                         // Even though if we are in this block we already know it will fail to convert 
                        }
                        catch (FormatException ex)
                        {
                            Console.WriteLine(ex.Message + " Please enter a valid integer."); // Lets the user know the error
                            Console.ReadLine(); // Allows the user to read the error message
                            Console.Clear(); // Clears the console
                        }
                        catch (OverflowException ex)
                        {
                            Console.WriteLine(ex.Message + " Please enter a smaller number. This program can not handle a vlue that large."); // Lets the user know the error
                            Console.ReadLine(); // Allows the user to read the error message
                            Console.Clear(); // Clears the console
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message + "Unexpected error"); // Lets the user know the error
                            Console.ReadLine(); // Allows the user to read the error message
                            Console.Clear(); // Clears the console
                        }

                        return false; // We return false here because in order to be inside this if black then input was not a valid int
                    }
                    return true; // We return true here because in order to reach this point then input is able to be converted to an int
                }
                else if (typeof(T) == typeof(double)) // Check if it T was declared as a double when the function is called
                {
                    // TryParse returns true if input is a valid double
                    if (!(success = double.TryParse(input, out _))) // TryParse is a bool check, returning true if input can be parsed to an double
                    // We use _ because we do not know the result, and do not care for this function
                    // If success is false then we will enter the rest of the check
                    {
                        try
                        {
                            double test = double.Parse(input); // Forces an attempted conversion so we get an exception that can be displayed to the user
                                                               // Even though if we are in this block we already know it will fail to convert 
                        }
                        catch (FormatException ex)
                        {
                            Console.WriteLine(ex.Message + " Please enter a valid double."); // Lets the user know the error
                            Console.ReadLine(); // Allows the user to read the error message
                            Console.Clear(); // Clears the console
                        }
                        catch (OverflowException ex)
                        {
                            Console.WriteLine(ex.Message + " Please enter a smaller number. This program can not handle a vlue that large."); // Lets the user know the error
                            Console.ReadLine(); // Allows the user to read the error message
                            Console.Clear(); // Clears the console
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message + "Unexpected error"); // Lets the user know the error
                            Console.ReadLine(); // Allows the user to read the error message
                            Console.Clear(); // Clears the console
                        }

                        return false; // We return false here because in order to be inside this if black then input was not a valid int
                    }
                    return true; // We return true here because in order to reach this point then input is able to be converted to an int
                }
                else if (typeof(T) == typeof(bool)) // Check if T was declared as a bool when the function is called
                {
                    // TryParse returns true if input is a valid bool
                    if (!(bool.TryParse(input, out _))) // TryParse is a bool check, returning true if input can be parsed to a bool
                    {
                        try
                        {
                            bool test = bool.Parse(input); // Forces an attempted conversion so we get an exception that can be displayed to the user
                                                           // Even though if we are in this block we already know it will fail to convert 
                        }
                        catch (FormatException ex) // Catches any format exceptions that may occur
                        {
                            Console.WriteLine(ex.Message + " The information entered is not valid. You must enter True or False."); // Lets the user know the error
                            Console.ReadLine(); // Allows the user to read the error message
                            Console.Clear(); // Clears the console
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message + "Unexpected error"); // Lets the user know the error
                            Console.ReadLine(); // Allows the user to read the error message
                            Console.Clear(); // Clears the console
                        }
                    }
                    return true;
                }
                else if (typeof(T) == typeof(char)) // Check if it T was declared as a char when the function is called
                {
                    return input.Length == 1; // A char is only one character, this is a bool check to confirm the entered value is only one char long
                }
                else if (typeof(T) == typeof(string)) // Check if T was delcared as a string when the function is called
                {
                    return !string.IsNullOrWhiteSpace(input); // Checks to make sure the string is not null, whitespace or empty
                                                              // Whitespace means that only spaces(" "), new lines(\n) and tabs(\t) exists in the variable
                                                              // Empty means it has a lenght of 0, no characters at all ("")
                                                              // Null is less that 0. The variable has nothing at all assigned to it, the variable was declared and that was it.
                }
                else // If none of the above types matcj we return false.
                     // (If i ever write a code and reach this point i would add the new variable type to this function.)              
                {
                    Console.WriteLine("You have not entered this type of variable to this function. You will need to add it for it to work."); // Note for myself when writing the program and doing debugging
                    Console.ReadLine(); // Allows me to read the message
                    Console.Clear(); // Clears the console
                    return false; // returns the function as false
                }              
            }
            catch (Exception)
            {
                // In case any unexpected error occurs (shouldn’t happen often)
                return false;
            }
        } // End of function Exceptions check
    } // End of class
} // End of namespace
