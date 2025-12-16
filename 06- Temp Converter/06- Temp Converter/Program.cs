namespace _06__Temp_Converter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool convertAgain = true;
            while (convertAgain)
            {
                Console.WriteLine("Choose a conversion option:\n1- F -> C\n2- C -> F");
                string conversion = Console.ReadLine();

                do
                {
                    if (conversion == "1" || conversion == "2") //needs to be a || not a &&
                    {
                        break;
                    }
                    Console.WriteLine("Choose a conversion option:\n1- F -> C\n2- C -> F");
                    conversion = Console.ReadLine();
                } while (true);

                while (true)
                {
                    try
                    {
                        if (conversion == "1") //needs to be a == not a =
                        {
                            Console.WriteLine("Please enter a temperature in fahrenheit");
                            double temp = Convert.ToDouble(Console.ReadLine());
                            double convertedTemp = (5 * temp) - 160 / 9;
                            Console.WriteLine($"{temp}°F is equivalent to {convertedTemp}°C");
                        }
                        else if (conversion == "2")
                        {
                            Console.WriteLine("Please enter a temperature in celsius");
                            double temp = double.Parse(Console.ReadLine()); //should be Console.ReadLine not Console.WriteLine
                            double convertedTemp = (temp * 9 / 5) + 32;
                            Console.WriteLine($"{temp}°C is equivalent to {convertedTemp}°F");
                        }
                    }
                    catch (FormatException ex) //you should be catching a FormatException here, it is not possible in this program to have a DivideByZeroException
                    {
                        Console.WriteLine("The value you entered is not a number. Press enter to try again.");
                        Console.ReadLine();
                        continue; //added a continue to restart this while loop instead of ending the program
                    }
                    catch (Exception ex) // added a catch for all unseen errors
                    {
                        Console.WriteLine(ex.Message);
                        Console.ReadLine();
                        continue; //added a continue to restart this while loop instead of ending the program
                    }
                    break; //Added a break to leave the loop
                }

                while (true)
                {
                    Console.WriteLine("Do you want to do another conversion? (y/n)");
                    string repeat = Console.ReadLine().ToLower(); //you had this converting the input to upper case I switched it to lower case

                    if (repeat == "y")
                    {
                        break; //added a break here to exit this while loop and return to the main while loop
                    }
                    else if (repeat == "n")
                    {
                        Console.WriteLine("Thank you, see you soon!");
                        convertAgain = false;
                        break;
                    }
                    else
                    {
                        continue;
                    }
                }
            }
        }
    }
}
