using System.Runtime.InteropServices.Marshalling;

namespace _14__Vending_Machine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Sets the starting snacks in the machine
            Snack snack1 = new Snack("Chips", 1.50, "A1");
            Snack snack2 = new Snack("Soda", 1.25, "A2");
            Snack snack3 = new Snack("Candy", 0.75, "A3");
            Snack snack4 = new Snack("Chocolate", 2.00, "A4");
            Snack snack5 = new Snack("Gum", 0.50, "A5");

            // Adds the snacks to the list
            List<Snack> snacks = new List<Snack>();
            snacks.Add(snack1);
            snacks.Add(snack2);
            snacks.Add(snack3);
            snacks.Add(snack4);
            snacks.Add(snack5);

            // Establishes the vendingMachine
            List<Snack> cart = new List<Snack>();
            VendingMachine vendingMachine = new VendingMachine(snacks, cart);

            // The program
            while (true)
            {
                Console.Clear();
                VendingMachine.ShowMenu(vendingMachine, snacks, cart);
            }
        }
    }// Methods go above this point
}
