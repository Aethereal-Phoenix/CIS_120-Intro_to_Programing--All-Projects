using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reflection.PortableExecutable;

namespace _08__Midterm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool numberGame = false; // Set the game loop to false
            bool playAgain = false; // Set the end of game menu loop to false
            bool mainMenu = true; // Sets the start of game menu to true
            int hints = 0; // Sets the starting value for hints
            int guesses = 0; // Sets the starting value for guesses
            string[] winLoss = new string[10]; // Array to track if the player won or lost
            string[] diffArray = new string[10]; // Array to track what difficulty the player was on
            int[] numGuess = new int[4]; // Array to track what gueeses have been made in a single game
            int[] numHint = new int[9]; // Array to track what hints have been made in a single game
            int[] guessCount = new int[10]; //Array to track how many guesses were used in a single game
            int maxVal = 0; // Sets the starting value for maxVal
            int maxGuess = 0; // Sets the starting value for maxGuess
            int randNum = 0; // Sets the starting value for randNum
            for (int i = 0; i < 10; i++) // Largest for loop to allow the game to run multiple times
            {
                Random random = new Random(); // To generate random numbers
                int difficulty = 0; // Sets the difficulty variable to 0 to prevent accidentle actions
                string chosenDiff = " "; // Resets the choosenDiff to " " so the wrong input is not saved
                while (mainMenu) // Main menu used before every game
                {
                    // Clear numGuess array
                    for (int r = 0; r < numGuess.Length; r++)
                    {
                        numGuess[r] = 0;
                    }

                    // Clear numHint array
                    for (int r = 0; r < numHint.Length; r++)
                    {
                        numHint[r] = 0;
                    }

                    // Beggining of the text for the mainMenu choices
                    Console.WriteLine("WOULD YOU LIKE TO PLAY A GAME???");
                    Console.WriteLine("Today we are going to guess a random number.");
                    Console.WriteLine("You can either guess the number or ask for a hint at any time.");
                    Console.WriteLine("Would you like to play on easy, medium, or hard.");
                    Console.WriteLine("1 --> Easy --> 1-10");
                    Console.WriteLine("2 --> Medium --> 1-100");
                    Console.WriteLine("3 --> Hard --> 1-1000");
                    Console.WriteLine("Type 1, 2, or 3 to get started.");
                    // End of mainMenu text
                    try // Assinging a value to difficulty
                    {
                        difficulty = int.Parse(Console.ReadLine()); // Assigns the user input to the difficulty variable
                        Console.Clear(); // Clears the screen
                    }
                    catch (FormatException ex) // Catching formatExceptions
                    {
                        Console.Clear(); // Ensures the screen is clear before sending the error message
                        Console.WriteLine(ex.Message + " Please try again."); // Outputs text to the user explaing the error
                    }

                    if (difficulty == 1) // Checks to see if the player wants to play on easy
                    {
                        chosenDiff = "Easy"; // Sets the chosenDiff to Easy to be saved later
                        maxGuess = 2; // Sets what the max guesses are for later calculations
                        guesses = 2; // Sets the guess count so that it can be counted down from
                        hints = 5; // Sets the hint count so that it can be counted down from
                        maxVal = 10; // Sets the upper limit of the game for later calculations
                        randNum = random.Next(1, 11); // Chooses a random number
                        numberGame = true; // Sets the numberGame while loop to true
                        Console.Clear(); // Clears the console
                        diffArray[i] = chosenDiff; // Saves the difficulty for the game to the proper array location
                        mainMenu = false; // Leaves the mainMenu
                    }
                    else if (difficulty == 2) // Checks to see if the player wants to play on medium
                    {
                        chosenDiff = "Medium"; // Sets chosenDiff to Medium to be saved later
                        maxGuess = 3; // Sets what the max guesses are for later calculation
                        guesses = 3; // Sets the guesses count so that it can be counted down from
                        hints = 7; // Sets hint count so that it can be counted down from
                        maxVal = 100; // Sets the upper limit of the game for later calculations
                        randNum = random.Next(1, 101); // Chooses a random number
                        numberGame = true; // Set the numberGame while loop to true
                        Console.Clear(); // Clears the console
                        diffArray[i] = chosenDiff; // saves the difficulty for the game to the proper array location
                        mainMenu = false; // Leaves the main menu
                    }
                    else if (difficulty == 3) // Checks to see if the player wants to play on hard
                    {
                        chosenDiff = "Hard"; // Sets chosenDiff to Hard to be saced later
                        maxGuess = 4; // Sets the max guesses are for later calculations
                        guesses = 4; // Sets the guesse count so that it can be counted down from
                        hints = 9; // Sets the hint count so that it can be counted down from
                        maxVal = 1000; // Sets the upper limit of the game for later calculations
                        randNum = random.Next(1, 1001); // Chooses a random number
                        numberGame = true; // Set the numberGame while loop to trye
                        Console.Clear(); // Clears the screen
                        diffArray[i] = chosenDiff; // Saves the difficulty for the game to the proper array location
                        mainMenu = false; // Leaves the main menu
                    }
                    else if ((difficulty != 1) && (difficulty != 2) && (difficulty != 3)) // Checks for an invalid inout that is not a format exception
                    {
                        Console.WriteLine("Invalid Input. Please try again."); // Lets the user know their inout was invalid
                        Console.WriteLine("Press any ENTER to continue");
                        Console.ReadLine();  // Lets the user read before continuing
                        Console.Clear(); // Clears the screen
                    }
                }//game start menu

                int guessIndex = 0; // Assigns and resets the guessIndex count
                int hintIndex = 0; // Assigns and resets the hintIndex Count
                while (numberGame) // Checks to see if numberGame is true
                {
                    int guess = 0; // Assigns and resets the guess variable for the next itteration
                    int hint = 0; // Assigns and resets the hiint variable for the next itteration

                    for (int b = 0; b < guessIndex; b++) // For loop to write what guesses have been made
                    {
                        Console.WriteLine("Guess " + (b + 1) + ") " + numGuess[b]); // Writes what guesses the user made in order
                    }

                    for (int a = 0; a < hintIndex; a++) // For loop to write what hints have been made
                    {
                        Console.WriteLine("Hint " + (a + 1) + ") " + numHint[a]); // Writes what hints the user asked for in order
                    }

                    int response = 0; // Assigns and resets the response variable
                    Console.WriteLine($"You have {guesses} GUESSES and {hints} HINTS left"); // Lets the user know how many guesses and hints they have left on the current game
                    Console.WriteLine($"A random number from 1 to {maxVal} has been selected."); // Reminds the user what to lower and upper limit of this game are
                    Console.WriteLine("Would you like to... \n1 --> make a guess\n2 --> get a hint"); // Asks the user what choice they would like to make

                    try // Attempts to assign the user response to an int variable
                    {
                        response = int.Parse(Console.ReadLine());
                        Console.Clear(); // CLears the screen
                    }
                    catch (FormatException ex) // Catches any format exceptions and sends the user back to the previous prompt
                    {
                        Console.Clear(); // Ensures the screen is clear before sending the error message
                        Console.WriteLine(ex.Message + " Please try again."); // lets the user know the issue
                    }

                    if (response == 1) // Beggining of the guesses block
                    {
                        if (guesses > 0) // Ensures the user has any guesses left to make
                        {
                            Console.WriteLine("Please enter your guess below"); // Prompts the user to make a guess

                            try // Attempts to assign the user response to an int variable
                            {
                                guess = int.Parse(Console.ReadLine());
                                Console.Clear(); // Clears the screen
                            }
                            catch (FormatException ex) // Catches any format exceptions
                            {
                                Console.Clear(); // Ensures the screen is clear before sending the error message
                                Console.WriteLine(ex.Message + " Please try again."); // Lets the user know the issue
                                Console.WriteLine("Press ENTER to continue");
                                Console.ReadLine(); // Gives the users a chance to read before continuing
                                Console.Clear(); // Clears the screen
                                continue;
                            }

                            if ((guess < 1) || (guess > maxVal)) // Checks to see if the guess is within the limits of the current game
                            {
                                Console.WriteLine("The number entered falls outside of the game."); // Lets the user know the selected number is not allowed
                                Console.WriteLine("Please try again.");
                                Console.WriteLine("Press ENTER to continue");
                                Console.ReadLine(); // Give the user a chance to read before continuing
                                Console.Clear(); // Clears the screen
                            }
                            else if (guess == randNum) // Checks to see if the number selected is the correct number
                            {
                                Console.WriteLine($"{guess} is the correct answer.\nCONGRATULATIONS."); // Lets the user know they won
                                Console.WriteLine("Press ENTER to continue");
                                Console.ReadLine(); // Lets the user read before continuing
                                Console.Clear(); // Clears the screen
                                guesses--; // Reduces the number of guesses the user has left to properly count with another variable
                                //win = true; // Sets the win condition to true to be saved with this game
                                winLoss[i] = "Win "; // if win is true then saves Win to the current game
                                playAgain = true; // Sets the play again loop to true
                            }
                            else if ((guess != randNum) && (guess != 0) && (guess <= maxVal)) // Ensures the number selected for the guess is not the correct number
                            {
                                Console.WriteLine($"{guess} is not the number you are looking for."); // Lets the user know that the number selected is not correct
                                Console.WriteLine("Press ENTER to continue");
                                guesses--; // Reduces the number of guesses the user has left
                                Console.ReadLine(); // Lets the user read the screen before continuing
                                Console.Clear(); // Clears the screen

                                if (guesses == 0) // Checks to see if the user is out of guesses
                                {
                                    Console.WriteLine("Unfortunately you have run out of guesses."); // Let's the user know that they are out of guesses
                                    Console.WriteLine("Press ENTER to continue");
                                    Console.ReadLine(); // Lets the user read before continuing
                                    Console.Clear(); // Clears the screen
                                    //lose = true; // Sets the lose bool to true for later saving
                                    winLoss[i] = "Loss"; // if lose is true then saves Lose to the current game
                                    playAgain = true; // Sets playAgain to true to move to the playAgain while loop
                                }
                            }
                        }

                        if ((guessIndex < numGuess.Length) && (guess <= maxVal) && (guess > 0)) // // Checks to make sure that their is a spot in the array to assign the current guess to and the entered number was valid
                        {
                            numGuess[guessIndex] = guess; // Assigns the most recent valid guess to the current guessIndex point for this game
                            guessIndex++; // Moves the guessIndex up one to match the number of guesses made.
                        }
                    }
                    else if (response == 2) // Checks if the user selected hint for the menu AND that the user still has any hints to receive
                    {
                        if (hints == 0) // Checks to see if the user has any hints left to use
                        {
                            Console.WriteLine("Sorry you have used all of your hints."); // lets the user know they have run out of hints
                            Console.WriteLine("You will now need to try to guess your answer.");
                            Console.WriteLine("Press ENTER to continue");
                            Console.ReadLine(); // Lets the user read before continuing
                            Console.Clear(); // Clears the screan

                        }
                        else if (hints > 0) // Checks to see if the users hints are more than 0
                        {
                            Console.WriteLine("Please enter a number below and a hint will be provided."); // Prompts the user to enter a number to be given a hint
                            try // Attempts to convert the input into an int variable
                            {
                                hint = int.Parse(Console.ReadLine()); // Asigns the enteresd value to the hint variable
                                Console.Clear(); // Clears the screen
                            }
                            catch (FormatException ex) // Catches any possible format exceptions
                            {
                                Console.Clear(); // Ensures the screen is clear before sending the error message
                                Console.WriteLine(ex.Message + " Please try again."); // Lets the user know the issue with their input
                                Console.WriteLine("Press ENTER to continue");
                                Console.ReadLine(); // Lets the user read before continuing
                                Console.Clear(); // Clears the screen
                            }

                            if ((hint < 1) || (hint > maxVal)) // Checks to see if the entered number is valid for the current game
                            {
                                Console.WriteLine("The number you entered is outside the bounds of this game difficulty. Please try again."); // lets the user know that the number is not valid
                                Console.WriteLine("Press ENTER to continue");
                                Console.ReadLine(); //Lets the user read before continuing
                                Console.Clear(); // Clears the screen
                            }
                            else if (hint > randNum) //Checks to see if the number is larger that the randumly selected number
                            {
                                Console.WriteLine($"{hint} is larger than the number you are looking for.\nPlease try again."); // Lets the user know the number selected is larger than what they entered
                                Console.WriteLine("Press ENTER to continue");
                                hints--; // Reduces the number of hints the user has left

                                if (hint <= (randNum + 10)) // Checks to to see if the hint is within ten over the randum number
                                {
                                    Console.WriteLine($"{hint} is within 10 of the random number."); // Lets the user know that the randum number is within 10 of their hint attempt
                                }

                                if (randNum % hint == 0) // checks to see if the randum number is divisble by the hint given
                                {
                                    Console.WriteLine($"The random number is divisible by {hint}"); // Lets the user know that the randum number is divisible by the hint input
                                }

                                Console.ReadLine(); // After writing all lines appropiate lets the user read before cotinuing
                                Console.Clear(); // Clears the screen
                            }
                            else if (hint < randNum) // Checks to see if the hint is less that the randum number
                            {
                                Console.WriteLine($"{hint} is smaller than the number you are looking for.\nPlease try again."); // Lets the user know that the number they input is smalled than the randum number
                                Console.WriteLine("Press ENTER to continue");
                                hints--; // Reduces the number of hints left for the user in the current game.

                                if (hint >= (randNum - 10)) // Checks to see if the hint inout is lager or equal to 10 below the random number
                                {
                                    Console.WriteLine($"{hint} is within 10 of the random number."); // Lets the user know that the hint input is within 10 of the randum number
                                }

                                if (randNum % hint == 0) // Checks to see if the randum number is divisble by the hint input
                                {
                                    Console.WriteLine($"The random number is divisible by {hint}"); // Lets the user know the randum number is divisble by the hint inout
                                }

                                Console.ReadLine(); // After writing all lines appropiate lets the user read before cotinuing
                                Console.Clear(); // Clears the screen
                            }
                            else if (hint == randNum) // Checks to see if the hint inout is equal to the randum number
                            {
                                Console.WriteLine($"{hint} is neither smaller nor larger than the number you are looking for.\nPlease try again."); // Lets the user know the hint inout is equal to the randum number
                                Console.WriteLine("Press ENTER to continue");
                                hints--; // Reduces the number of hints the user has left
                                Console.ReadLine(); // Lets the user read before continuing
                                Console.Clear(); // Clears the screen
                            }

                            if ((hintIndex < numGuess.Length) && (hint <= maxVal) && (hint != 0)) // Checks to make sure that their is a spot in the array to assign the current hint to and the entered number was valid
                            {
                                numHint[hintIndex] = hint; // Assings the current guess to the correct location in the array
                                hintIndex++; // Moves the hintIndex to the next location
                            }
                        }
                    }
                    else if ((response != 1) && (response != 2)) // Checks for an invalid inout that is not a format exception
                    {
                        Console.WriteLine("Invalid Input. Please try again."); // Lets the user know their inout was invalid
                        Console.WriteLine("Press any ENTER to continue");
                        Console.ReadLine();  // Lets the user read before continuing
                        Console.Clear(); // Clears the screen
                    }

                    if ((playAgain == true) && (i == 9))
                    {
                        // After the final game leader board
                        guessCount[i] = maxGuess - guesses; // Saves the number of guesses used to the final game
                        Console.WriteLine("Game #       Difficulty      Win/Loss        Guesses"); // Writee the top categories for the leader board
                        for (int z = 0; z <= 9; z++) // Runs the loop a number of times equal to the number of games played
                        {
                            Console.WriteLine($"Game {z + 1}          {diffArray[z]}          {winLoss[z]}             {guessCount[z]}"); // Lets the user know one each game what difficulty they were on, if they won or lost, and how many guesses they used
                        }
                        Console.WriteLine("Have a good day."); // Lets the user know to have a good day
                        Console.WriteLine("Press ENTER to continue");
                        Console.ReadLine(); // Lets the user read before continuing
                        Console.Clear(); // Clears the screen
                        return; // Terminates the game
                    }

                    while (playAgain && (i != 9)) // Beggining of the menu to see if the user wants to play again
                    {
                        guessCount[i] = maxGuess - guesses; // Assigns the number of guesses used to the correct game
                        Console.WriteLine($"The random number was {randNum}"); // tells the user what the randum number was
                        Console.WriteLine($"You chose the {chosenDiff} difficulty."); // Lets the user know what difficulty they were one
                        Console.WriteLine($"You guessed {guessCount[i]} times."); // Lets the user know how many times they guessed


                        int again = 0; // assings the again variable for below and sets it to 0
                        Console.WriteLine("Would you like to play again?\n1 --> Yes\n2 --> No"); // Asks the user if they want to play again
                        try // Attempts to save the inout to again
                        {
                            again = int.Parse(Console.ReadLine());
                            Console.Clear(); // clears the screen
                        }
                        catch (FormatException ex) // Catches any possible format exceptions
                        {
                            Console.Clear(); // Ensures the screen is clear before sending the error message
                            Console.WriteLine(ex.Message + " Please try again."); // Lets the user know the issue with their input
                            Console.WriteLine("Press ENTER to continue");
                            Console.ReadLine(); // Lets the user read before continuing
                            Console.Clear(); // Clears the screen
                        }

                        if (again == 1) // Checks to see if the user wants to play again
                        {
                            Console.WriteLine("Very well. We will play again.");
                            Console.WriteLine("Press ENTER to continue");
                            Console.ReadLine(); // Lets the user read before continuing
                            Console.Clear(); // Clears the screen
                            mainMenu = true; // Sets the mainMenu to true
                            numberGame = false; // Sets the numberGame to fals
                            playAgain = false; // Sets the playAgain to false
                            break; // Breaks out of the current loop
                        }
                        else if (again == 2) // Checks to see if the user does not want to pay again
                        {
                            Console.WriteLine("Game #       Difficulty      Win/Loss        Guesses"); // Writee the top categories for the leader board
                            for (int z = 0; z <= i; z++) // Runs the loop a number of times equal to the number of games played
                            {

                                Console.WriteLine($"Game {z + 1}          {diffArray[z]}          {winLoss[z]}          {guessCount[z]}"); // Lets the user know one each game what difficulty they were on, if they won or lost, and how many guesses they used
                            }
                            Console.WriteLine("Have a good day."); // Lets the user know to have a good day
                            Console.WriteLine("Press ENTER to continue");
                            Console.ReadLine(); // Lets the user read before continuing
                            Console.Clear(); // Clears the screen
                            return; // Terminates the ganme
                        }
                        else if ((again != 1) && (again != 2)) // Checks if the imout was valid
                        {
                            Console.WriteLine("Invalid Input. Please try again."); // Lets the user know the input was invalid
                            Console.WriteLine("Press ENTER to continue");
                            Console.ReadLine(); // Lets the user read before continuing
                            Console.Clear(); // Clears the screen
                        }
                    }//play again menu
                }//actual game play
            }
        }
    }
}

// Need to finish adding comments to the beggining, have anica proof read, and double check all comments were made on the entire program.