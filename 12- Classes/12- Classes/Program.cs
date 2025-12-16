namespace _12__Classes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // User is prompted on what way they want to use to create a character
            bool charCreator = true;
            while (charCreator)
            {

                Console.Clear();
                int makeChar = NumberCollect("Would you like to create D&D character today?\n1) Yes(Will create a custom character)\n2) No(Will use a default character)\n3) Exit");
                if (makeChar == 1) // Custom character
                {
                    DnDCharCreator customChar = BuildCharacter();
                    DisplayCharacter(customChar);
                    Console.ReadLine();
                }
                else if (makeChar == 2) // Uses default character
                {
                    DnDCharCreator defaultChar = new DnDCharCreator();
                    DisplayCharacter(defaultChar);
                    Console.ReadLine();
                }
                else if (makeChar == 3) // Exits the program
                {
                    return;
                }
                else continue; // Loops back to the begining so the user can reattempt
            }
        }

        public static void DisplayCharacter(DnDCharCreator character) // Displays all the character information from the object
        {
            Console.WriteLine("Here is your character details:");
            Console.WriteLine($"Species: {character.charSpecies}");
            Console.WriteLine($"Level: {character.charLevel}");
            Console.WriteLine($"Gold: {character.charGold}");
            Console.WriteLine($"Darkvision: {(character.charDarkvision ? "Yes" : "No")}");
            Console.WriteLine($"Class: {character.charClass}");
        }

        public static DnDCharCreator BuildCharacter() // A single function that calls on functions from the DnDCharCreator class to gather all needed info
        {
            string species = DnDCharCreator.Species();
            int level = DnDCharCreator.Level();
            double gold = DnDCharCreator.GoldCalculator(species, level);
            bool darkvision = DnDCharCreator.Darkvision(species);
            string charClass = DnDCharCreator.charClassTxt[DnDCharCreator.Class()];
            return new DnDCharCreator(species, level, gold, darkvision, charClass);
        }

        public static int NumberCollect(string userMessage) // Displays a string that was input and collects and returns an int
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
    }

    
}
