namespace Object_oriented_programing_demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Hello, welcome to Burger!\nPlease choose an option:\n1) Regular\n2) Special\n3) Exit");
                string userChoice = Console.ReadLine();

                if (userChoice == "3")
                {
                    break;
                }
                else if (userChoice == "1")
                {
                    Cheeseburger cheeseburger = new Cheeseburger();
                }
                else if (userChoice == "2")
                {
                    Cheeseburger cheeseburger = PlaceOrder();
                    while (true)
                    {
                        Console.WriteLine($"Your buger is {cheeseburger.rarity}.\n1- Cook it more\n2- Looks good");

                        string userInput = Console.ReadLine();
                        if (userInput == "2")
                        {
                            break; // Break inner loop
                        }
                        else if (userInput == "1")
                        {
                            cheeseburger.Cook();
                        }
                    }
                    // Display Price
                    DisplayReceipt(cheeseburger);
                }
            }
        }
        // Functions
        public static Cheeseburger PlaceOrder()
        {
            // Get number of patties
            Console.WriteLine("How many patties do you want?");
            int pattyNum = int.Parse(Console.ReadLine());
            Console.Clear();

            // Get Bun type
            Console.WriteLine("What kind of bun would you like?");
            string bunType = Console.ReadLine();
            Console.Clear();

            // Get toppings
            Console.WriteLine("Would you like toppings? Y/N");
            string toppingsChoice = Console.ReadLine();
            bool toppings = toppingsChoice.ToLower() == "y" ? true : false;
            Console.Clear();

            // Get Rarity
            Console.WriteLine("Please choose a rarity:");
            for (int i = 0; i < Cheeseburger.rarityText.Length; i++)
            {
                Console.WriteLine($"{i + 1}- {Cheeseburger.rarityText[i]}");
            }
            int rarity = int.Parse(Console.ReadLine()) - 1;

            return new Cheeseburger(pattyNum, bunType, toppings, rarity);
        }

        public static void DisplayReceipt(Cheeseburger cheeseburger)
        {
            Console.WriteLine($"Here is your order");
            Console.WriteLine($"Patties- {cheeseburger.pattyNum}");
            Console.WriteLine($"BunType- {cheeseburger.bunType}");
            Console.WriteLine($"Toppings- {cheeseburger.toppings}");
            Console.WriteLine($"Rarity- {Cheeseburger.rarityText[cheeseburger.rarity]}");
            Console.WriteLine($"Total- ${cheeseburger.GetPrice}");
            Console.ReadLine();
        }
    }
}
