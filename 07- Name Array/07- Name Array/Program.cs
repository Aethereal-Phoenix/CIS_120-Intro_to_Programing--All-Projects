using System.Diagnostics.CodeAnalysis;

namespace _07__Name_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Allows the program to repeat as many times as the user wants
            bool tryAgain = true;
            while (tryAgain)
            {
                // Get user input for fullName
                Console.WriteLine("what is your first and then your last name");
                string fullName = Console.ReadLine();
                Console.Clear(); // Clears the console to write the results

                // Make the char array called nameArray
                char[] nameArray = new char[fullName.Length];

                // Writes the length of the users full name
                Console.WriteLine($"The total number of Letters in your full name is {fullName.Length - 1}.");

                // turn the fullName variable into a char array called nameArray
                for (int i = 0; i < nameArray.Length; i++)
                {
                    nameArray[i] = fullName[i];
                    continue;
                }

                for (int i = 0; i < nameArray.Length; i++)
                {
                    // Determining the length of the first name
                    if (i == 0)
                    {
                        // Checking for the length of the first name
                        for (int x = 0; x < nameArray.Length; x++)
                        {
                            // Finds the space to determine first name length
                            if (nameArray[x] == ' ')
                            {
                                // Writes the length of the users first name
                                Console.WriteLine($"The total number of letters in your first name is {x}");
                                break;
                            }
                            // Repeats the check until a result is found
                            else if (nameArray[x] != ' ')
                            {
                                continue; // Exits the if block
                            }
                        }
                    }
                    // Checks for a space to determine if we are on the last name
                    else if (nameArray[i - 1] == ' ')
                    {
                        nameArray[i] = Convert.ToChar(nameArray[i].ToString().ToUpper()); // Converts last initial to uppercase
                        nameArray[0] = Convert.ToChar(nameArray[0].ToString().ToUpper()); // Converts first initial to uppercase
                        Console.WriteLine(nameArray[0] + "." + nameArray[i] + "."); // Writes the first and Last initial
                        for (int y = i; y < fullName.Length; y++)
                        {                            
                            if (y == i)
                            {
                                nameArray[y] = Convert.ToChar(nameArray[y].ToString().ToUpper()); // Converts the first letter in the last name to uppercase
                                Console.Write(nameArray[y]); // Writes the first letter of the last name
                            }
                            else
                            {
                                Console.Write(nameArray[y]); // Writes the rest of the last name
                            }
                        }
                        //Gives the user time to look at the result
                        Console.WriteLine();
                        Console.ReadLine();
                        Console.Clear();
                    }
                }

                // Asks the user if they wish to repeat with another name
                while (true)
                {
                    Console.WriteLine("Would you like to do another name? \nYes \nNo");
                    string anotherName = Console.ReadLine().ToUpper();

                    if (anotherName == "YES")
                    {
                        Console.Clear();
                        break;
                    }
                    else if (anotherName == "NO")
                    {
                        Console.Clear();
                        Console.WriteLine("Thank you have a wonderful day.");
                        tryAgain = false;
                        return;
                    }
                    else 
                    {
                        Console.Clear();
                        Console.WriteLine("Invalid input please enter yes or no.");
                    }
                }
            }
        }
    }
}
