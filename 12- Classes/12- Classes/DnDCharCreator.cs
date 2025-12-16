using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12__Classes
{
    class DnDCharCreator
    {
        // Establishes all of the properties for this class
        public string charSpecies;
        public int charLevel;
        public double charGold;
        public bool charDarkvision;
        public string charClass;
        public static string[] charClassTxt = {"Artificer", "Barbarian", "Bard", "Clerid", "Druid", "Fighter", "Monk", "Paladin", "Ranger", "Rogue", "Sorcerer", "Warlock", "Wizard"};

        // Constructors
        public DnDCharCreator() // Default constructor. When the constructor is call but nothing is run through, this is what the constructor will set the new object to
        {
            charSpecies = "Human";
            charLevel = 1;
            charGold = 50;
            charDarkvision = false;
            charClass = DnDCharCreator.charClassTxt[5];
        }

        public DnDCharCreator(string charSpecies, int charLvl, double charGold, bool charDarkvision, string charClass) // Constructor that sets each of the properties to a custom value as determined by the various methods for collecting and setting the information
        {
            this.charSpecies = charSpecies;
            this.charLevel = charLvl;
            this.charGold = charGold;
            this.charDarkvision = charDarkvision;
            this.charClass = charClass;
        }

        
        // Methods
        public static string Species() // Collects and returns the species choice
        {
            string speciesChoice = "";
            bool species = true;
            while (species)
            {
                speciesChoice = SpeciesDefine(NumberCollect("Welcome. We will now put together the basics for your first D&D character.\nWe just need to collect some information first.\nPlease enter what species you would like to be?\n \n1) Human\n2) Elf\n3) Dwarf\n4) Orc\n5) Goblin\n6) Default character"));
                if (speciesChoice == "")
                {
                    continue;
                }
                return speciesChoice;
            }
            return speciesChoice;
        }

        public static int Level() // Collects and returns the level choice
        {
            int charLvl = 0;
            bool level = true;
            while (level)
            {
                charLvl = NumberCollect("Please select a number between 1 and 20.");
                if (charLvl < 1)
                {
                    Console.WriteLine("That number is to low. That would make you the equivalent of a commoner. Please try again.");
                    continue;
                }
                else if (charLvl > 20)
                {
                    Console.WriteLine("Sorry being that high of a level would make you on par with the gods. We need to bring your strength down.");
                    continue;
                }
                return charLvl;
            }
            return charLvl;
        }
        public static double GoldCalculator(string species, int level) // Calculates the gold for the character using a string and an int as parameters and returns the final value
        {
            double goldMultiplier = 0;

            if (species == "Human")
            {
                goldMultiplier = 1;
            }
            else if (species == "Elf")
            {
                goldMultiplier = 1.75;
            }
            else if (species == "Dwarf")
            {
                goldMultiplier = 2;
            }
            else if (species == "Orc")
            {
                goldMultiplier = .5;
            }
            else if (species == "Goblin")
            {
                goldMultiplier = .25;
            }
            return (((level + 4) * goldMultiplier) * 10);
        }

        public static int Class() // Collects the class the user would like to be
        {
            int charClass = 0;
            bool classChoice = true;
            while (classChoice)
            {
                for (int i = 0; i < DnDCharCreator.charClassTxt.Length; i++)
                {
                    Console.WriteLine($"{i + 1}-- {DnDCharCreator.charClassTxt[i]}");
                }
                charClass = (NumberCollect("Please enter the number that corresponds with the class you would like to be.") - 1);
                if (charClass > 13 || charClass < 1)
                {
                    continue;
                }
               ;
                return charClass;
            }
            return charClass;
        }
        public static string SpeciesDefine(int charSpeciesChoice) // Takes an int and converts it to a string based on the argument
        {
            if (charSpeciesChoice == 1)
            {
                return "Human";
            }
            else if (charSpeciesChoice == 2)
            {
                return "Elf";
            }
            else if (charSpeciesChoice == 3)
            {
                return "Dwarf";
            }
            else if (charSpeciesChoice == 4)
            {
                return "Orc";
            }
            else if (charSpeciesChoice == 5)
            {
                return "Goblin";
            }
            else if (charSpeciesChoice == 6)
            {
                return "Default";
            }
            else return "";
        }

        public static bool Darkvision(string species) // Checks the valur of a string and return true or false based on the result
        {
            if (species == "Elf" || species == "Dwarf")
            {
                return true;
            }
            else
            {
                return false;
            }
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
