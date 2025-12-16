namespace Defensive_Programming_Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear(); //clear the terminal
                string inputLength = "";// Declare the variable and give default value

                try
                {
                    //get an input from the user and store it in a sting
                    Console.WriteLine("How many values do you nee to convert?");
                    inputLength = Console.ReadLine();

                    //attemnpt to convert user input to a number
                    int length = int.Parse(inputLength);


                    //loop requested number of times
                    for (int i = 0; i < length; i++)
                    {
                        while (true)
                        {
                            Console.Clear(); // clear the terminal
                            string inputMinutes = ""; //declare and assign default value
                            try
                            {
                                //get minute from user and store as string
                                Console.WriteLine("Please enter the number of minutes as a whole number");
                                inputMinutes = Console.ReadLine();

                                //attempt to conver minutes to and int
                                int minutes = int.Parse(inputMinutes);

                                // Calculate the number of hours and minutes
                                int hours = minutes / 60;
                                int remMinutes = minutes % 60;

                                //out put data to user
                                Console.WriteLine($"{minutes} minutes is equal to {hours}H and {remMinutes}M.");
                                Console.WriteLine("Press enter to continue");
                                Console.ReadLine(); //Wait for user input before clearing terminal

                                //break the inner while loop
                                break;
                            }
                            catch (FormatException ex) //catch the expected exception
                            {
                                Console.WriteLine($"{inputMinutes} is not valid integer. Please try again.");
                                Console.ReadLine(); //wait for user to interact before proceeding
                            }
                            catch (Exception ex) //catch unexpected exceptions
                            {
                                Console.WriteLine(ex.Message); //output message related to exception
                                Console.WriteLine("Press enter to continue.");
                                Console.ReadLine(); //wait for user before proceeding
                            }
                        }
                    }
                    //break the outer loop
                    break;
                }
                catch (FormatException ex) //catch the expected exception
                {
                    Console.WriteLine($"{inputLength} is not valid integer. Please try again.");
                    Console.ReadLine(); //wait for user to interact before proceeding
                }
                catch (Exception ex) //catch unexpected exceptions
                {
                    Console.WriteLine(ex.Message); //output message related to exception
                    Console.WriteLine("Press enter to continue.");
                    Console.ReadLine(); //wait for user before proceeding
                }
            
            }
        }
    }
}
