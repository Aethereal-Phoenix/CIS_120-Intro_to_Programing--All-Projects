namespace Array_Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create new string array
            string[] animalsArray = new string[5];

            //create new array to store names
            string[] namesArray = new string[animalsArray.Length];

            //use a for loop to populate the array
            for (int i = 0; i < animalsArray.Length; i++)
            {
                //get the species of animal
                Console.WriteLine("Please enter a species of animal:");
                animalsArray[i] = Console.ReadLine();
                Console.Clear(); //clear the terminal

                //get the animal name
                Console.WriteLine($"What is the {animalsArray[i]}'s name?");
                namesArray[i] = Console.ReadLine();
                Console.Clear(); //clear the terminal
            }

            //display the data back to the user
            for (int i = 0; i < animalsArray.Length; i++)
            {
                Console.WriteLine($"{i+1}-{namesArray[i]} the {animalsArray[i]}");
            }


            //Program to handle capitalization
            string myString = Console.ReadLine();

            //create an array of characters
            char[] myCharacters = new char[myString.Length];

            //populate the array of characters
            for (int i = 0; i < myString.Length; i++)
            {
                myCharacters[i] = myString[i]; 
            }

            //make the first character uppercase
            myCharacters[0] = Convert.ToChar(myCharacters[0].ToString().ToUpper());

            //capitalize each word
            for (int i = 0; i < myCharacters.Length; i++)
            {
                if (i > 0)
                {
                    if (myCharacters[i - 1] == ' ')
                    {
                        myCharacters[i] = Convert.ToChar(myCharacters[i].ToString().ToUpper());
                    }
                }
            }

            //output the newly effected string
            string goodString = new string(myCharacters); //convert char array into string
            Console.WriteLine(goodString)
        }
    }
}
