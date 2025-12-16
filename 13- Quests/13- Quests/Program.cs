namespace _13__Quests
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random(); // Random number generator
            Item dragonScales = new Item(); // Establishs the Dragon Scales item
            {
                dragonScales.Name = "Dragon Scales";
                dragonScales.Description = "Shiny scales from a dragon.";
                dragonScales.Amount = 0;
            }

            Item goldenGoblet = new Item(); // Establishs the Golden Goblet item
            {
                goldenGoblet.Name = "Golden Goblet";
                goldenGoblet.Description = "A goblet made of pure gold.";
                goldenGoblet.Amount = 0;
            }

            Quest dragonSlayer = new Quest(); // Establishs the Dragon Slayer quest
            {
                dragonSlayer.Name = "Dragon Slayer";
                dragonSlayer.RequiredItem = dragonScales.Name;
                dragonSlayer.RequiredAmount = 10;
                dragonSlayer.Complete = false;
                dragonSlayer.QuestItem = dragonScales;
            }

            Quest treasureHunter = new Quest(); // Establishs the Treasure Hunter quest
            {
                treasureHunter.Name = "Treasure Hunter";
                treasureHunter.RequiredItem = goldenGoblet.Name;
                treasureHunter.RequiredAmount = 10;
                treasureHunter.Complete = false;
                treasureHunter.QuestItem = goldenGoblet;
            }
            
            while (true) // Main game loop
            {
                bool adventuring = false;
                bool bountyBoard = true;
                while (bountyBoard) // While the player is at the bounty board
                {
                    int boardChoice = NumberCollect("Welcome adventurer! Before you stands a bounty board in a small village. You can take on quests to earn rewards. \nYou can also check the status of your quests and items.\nWhich option would you like to pick.\n1 => Quests available\n2 => Quest information\n3 => Go adventuring");

                    if (boardChoice == 1) // Available quest options
                    {
                        Console.WriteLine("Before your you see on the left most notice is a worn piece of parchment with the words:\n" + dragonSlayer.Name);
                        Console.WriteLine();
                        Console.WriteLine("On the right side of the notice board is a shiny piece of parchment with the words:\n" + treasureHunter.Name);
                        Console.ReadLine();
                        Console.Clear();
                        continue;
                    }
                    else if (boardChoice == 2) // Quest information options
                    {
                        Console.WriteLine("You can get more information about the quests by inspecting the papers\nWould you like to:\n1 => Check quest status\n2 => Check item status");
                        int statusChoice = NumberCollect("Which option would you like to pick.");

                        if (statusChoice == 1) // Quest status options
                        {
                            bool questCheck = true;
                            while (questCheck) // While the player is checking quest status
                            {
                                int questChoice = NumberCollect("You can check the status of your quests here.\n1 => Check Dragon Slayer quest\n2 => Check Treasure Hunter quest\nWhich option would you like to pick.");
                                if (questChoice == 1) // Dragon Slayer quest status
                                {
                                    Console.WriteLine(dragonSlayer.ToString());
                                    Console.ReadLine();
                                    Console.Clear();
                                    questCheck = false;
                                }
                                else if (questChoice == 2) // Treasure Hunter quest status
                                {
                                    Console.WriteLine(treasureHunter.ToString());
                                    Console.ReadLine();
                                    Console.Clear();
                                    questCheck = false;
                                }
                                else // Invalid choice
                                {
                                    Console.WriteLine("For a brief moment your brain goes silent. You forgot how to read for a minute. Please try again.");
                                    Console.ReadLine();
                                    Console.Clear();
                                    continue;
                                }
                            }
                        }
                        else if (statusChoice == 2) // Item status options
                        {
                            bool itemCheck = true;
                            while (itemCheck) // While the player is checking item status
                            {
                                Console.WriteLine("You can check the status of your items here.\n1 => Check Dragon Scales item\n2 => Check Golden Goblet item");
                                int itemChoice = NumberCollect("Which option would you like to pick.");
                                if (itemChoice == 1) // Dragon Scales item status
                                {
                                    Console.WriteLine(dragonScales.ToString());
                                    Console.ReadLine();
                                    Console.Clear();
                                    itemCheck = false;
                                }
                                else if (itemChoice == 2) // Golden Goblet item status
                                {
                                    Console.WriteLine(goldenGoblet.ToString());
                                    Console.ReadLine();
                                    Console.Clear();
                                    itemCheck = false;
                                }
                                else // Invalid choice
                                {
                                    Console.WriteLine("For a bried moment you forgot where you put your gear. Please try again.");
                                    continue;
                                }
                            }
                        }
                    }
                    else if (boardChoice == 3) // Going adventuring
                    {
                        Console.WriteLine("You step away from the bounty board and head out into the wilderness. You can hear the sounds of various animals and beasts in the distance. You ready your weapon and head out.");
                        Console.ReadLine();
                        Console.Clear();
                        adventuring = true;
                        bountyBoard = false;
                        break;
                    }
                    else // Invalid input
                    {
                        Console.WriteLine("After a long day of slaying trolls you stand their a bit confused. You regain your senses and look back to the board.");
                        Console.ReadLine();
                        Console.Clear();
                        continue;
                    }
                }

                while (adventuring) // The loop when the user is adventuring
                {
                    int adventureChoice = NumberCollect("You head out to the woods in search one of the items you need for the quests. What are you looking for?\n1) => Dragon Scales\n2) => Golden Goblets");

                    if (adventureChoice == 1) // Dragon hunting
                    {
                        Console.WriteLine("You remember that there has been sightings of smaller dragons in the area. You head out in search for them.");
                        int collectedAmount = random.Next(1 , 3); // Establishing a random number of either 1 or 2

                        Console.WriteLine($"After a few hours of searching you find the nest, and you collect {collectedAmount} Dragon Scales");
                        Console.ReadLine();
                        Console.Clear();
                        Console.WriteLine("After a succeful attempt to collect some dragon scales you head back to the small town.");
                        Console.ReadLine();
                        Console.Clear();
                        dragonScales.Amount += collectedAmount; // Adds the amount of dragon scales collected to the item
                        bountyBoard = true;
                        adventuring = false;
                    }
                    else if (adventureChoice == 2) // Searching for Golden Goblets
                    {
                        Console.WriteLine("You remember that there has been sightings of goblins in the area. You head out in search for them.");
                        int collectedAmount = random.Next(1 , 3);
                        Console.WriteLine($"After a few hours of searching you find the goblin camp. and you collect {collectedAmount} Golden Goblets");
                        Console.WriteLine($"After a succeful outing you head back to the small town.");
                        Console.ReadLine();
                        Console.Clear();
                        goldenGoblet.Amount += collectedAmount; // Adds the amount of golden goblets collected to the item
                        bountyBoard = true;
                        adventuring = false;
                    }
                    else // invalid Input
                    {
                        Console.WriteLine("You stand there for a moment confused. You regain your senses and look around.");
                        Console.ReadLine();
                        Console.Clear();
                        continue;
                    }
                }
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
