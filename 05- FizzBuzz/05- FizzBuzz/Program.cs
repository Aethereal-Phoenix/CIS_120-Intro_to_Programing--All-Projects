using System.ComponentModel.Design;

namespace _05__FizzBuzz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string exit = "";
            while (true)
            {
                exit = "";
                string input = "";
                bool playerTurn = false;
                int finalNumber;
                int currentNumber;
                while (true)
                {
                    Console.WriteLine("We will play a game called FizzBuzz.");
                    Console.WriteLine("We will start counting at 1.");
                    Console.WriteLine("Then if a number is divisible by 3 the correct response is Fizz.");
                    Console.WriteLine("Then if  number is divisible by 5 the correct response is Buzz.");
                    Console.WriteLine("If a number is divisble by both 3 and 5 the correct response is FizzBuzz");
                    Console.WriteLine("If a number is not divisible by 3 and/or 5 then the correct response is the next number.");
                    Console.WriteLine();
                    Console.WriteLine("How high would you like to count today?");
                    finalNumber = int.Parse(Console.ReadLine());
                    currentNumber = 1;

                    if (finalNumber >= 1)//verifying that value entered for finalNumber is a valid int
                    {
                        Console.WriteLine("Then let us get started.");
                        break;
                    }
                    else//prompting user to enter a valid input
                    {
                        Console.WriteLine("Please enter a correct response");
                    }//if loop to verify if value entererd for finalNumber is a valid int
                }//opening while loop

                for (int i = 1; i <= finalNumber; i++)//for loop to determine how long the game will loop
                {
                    if ((currentNumber <= finalNumber) && (playerTurn == false))
                    {
                        if ((currentNumber % 3 == 0) && (currentNumber % 5 == 0))//checking if the output should be FizzBuzz
                        {
                            Console.WriteLine("FizzBuzz");
                            if ((currentNumber + 1) <= finalNumber)
                            {
                                input = Console.ReadLine();
                                currentNumber++;
                                playerTurn = true;
                            }
                            else
                            {
                                break;
                            }
                        }
                        else if (currentNumber % 3 == 0)//checking if output should be Fizz
                        {
                            Console.WriteLine("Fizz");
                            if ((currentNumber + 1) <= finalNumber)
                            {
                                input = Console.ReadLine();
                                currentNumber++;
                                playerTurn = true;
                            }
                            else
                            {
                                break;
                            }
                        }
                        else if (currentNumber % 5 == 0)//checking if output should be Buzz
                        {
                            Console.WriteLine("Buzz");
                            if ((currentNumber + 1) <= finalNumber)
                            {
                                input = Console.ReadLine();
                                currentNumber++;
                                playerTurn = true;
                            }
                            else
                            {
                                break;
                            }
                        }
                        else//outputs the currentNumber
                        {
                            Console.WriteLine(currentNumber);
                            if ((currentNumber + 1) <= finalNumber)
                            {
                                input = Console.ReadLine();
                                currentNumber++;
                                playerTurn = true;
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                    else if ((currentNumber <= finalNumber) && (playerTurn == true))
                    {
                        if ((currentNumber % 3 == 0) && (currentNumber % 5 == 0))//checking to see if the player should input FizzBuzz
                        {
                            if (input == "FizzBuzz")//checking to see if the user did input FizzBuzz
                            {
                                currentNumber++;
                                playerTurn = false;

                            }
                            else//response if user failed to enter FizzBuzz
                            {
                                Console.WriteLine();
                                Console.WriteLine();
                                Console.WriteLine("Wrong Answer. Please try again.");
                                Console.WriteLine();
                                Console.WriteLine();
                                break;
                            }
                        }
                        else if (currentNumber % 3 == 0)//checking to see if user should input Fizz
                        {
                            if (input == "Fizz")//checking to see if user did input Fizz
                            {
                                currentNumber++;
                                playerTurn = false;
                            }
                            else//response if user failed to input Fizz
                            {
                                Console.WriteLine();
                                Console.WriteLine();
                                Console.WriteLine("Wrong Answer. Please try again.");
                                Console.WriteLine();
                                Console.WriteLine();
                                break;
                            }
                        }
                        else if (currentNumber % 5 == 0)//Checking to see if user should input Buzz
                        {
                            if (input == "Buzz")//checking to see if user did input Buzz
                            {
                                currentNumber++;
                                playerTurn = false;
                            }
                            else//response if user failed to input Buzz
                            {
                                Console.WriteLine();
                                Console.WriteLine();
                                Console.WriteLine("Wrong Answer. Please try again.");
                                Console.WriteLine();
                                Console.WriteLine();
                                break;
                            }
                        }
                        else
                        {
                            if (int.Parse(input) == currentNumber)//checking to see if user input currentNumber
                            {
                                currentNumber++;
                                playerTurn = false;
                            }
                            else
                            {
                                Console.WriteLine();
                                Console.WriteLine();
                                Console.WriteLine("Wrong Answer. Please try again.");
                                Console.WriteLine();
                                Console.WriteLine();
                                break;
                            }
                        }
                    }
                }

                Console.WriteLine();
                Console.WriteLine("Do you want to play again");
                Console.WriteLine("Yes or No");
                exit = Console.ReadLine();
                if (exit == "Yes")
                {
                    continue;
                }
                else if (exit == "yes")
                {
                    continue;
                }
                else if (exit == "No")
                {
                    return;
                }
                else if (exit == "no")
                {
                    return;
                }
                else
                {
                    break;
                }
            }
        }//end of main
    }
}
