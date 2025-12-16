using System.Security.Principal;

namespace _09__Food_Truck
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] menuItem = { "Cheeseburger", "Taco", "Hotdog", "Ice Creame" };
            double[] menuPrice = { 3.99, 1.99, 1.99, 2.49 };
            int[] cart = new int[4];
            double[] subtotal = new double[4];
            double total = 0;
            bool receipt = false;
            bool makeOrder = false;
            bool menu = true;
            
            while (menu)
            {
                Console.WriteLine("Welcome to the Food Truck!");
                Console.WriteLine("Here is the menu: ");
                for (int i = 0; i < menuItem.Length; i++)
                {
                    Console.WriteLine($"{menuItem[i]} - ${menuPrice[i]}");
                }
                Console.WriteLine("Would you like to order something? (Y/N)");
                string response = Console.ReadLine().ToUpper();
                Console.Clear();
                if (response == "N")
                {
                    break;
                }
                else if (response == "Y")
                {
                    makeOrder = true;
                    while (makeOrder)
                    {
                        for (int i = 0; i < menuItem.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {menuItem[i]} - ${menuPrice[i]}");
                        }
                        Console.WriteLine("What would you like to add to your order?");
                        Console.WriteLine("Or type x to finalize your order");
                        string order = Console.ReadLine();
                        for (int i = 0; i < cart.Length; i++)
                        {
                            if (order == $"{i + 1}")
                            {
                                int currAdd = 0;
                                Console.WriteLine($"How many {menuItem[i]} would you like?");
                                currAdd = int.Parse(Console.ReadLine());
                                cart[i] = cart[i] + currAdd;
                            }
                            else if (order == "x")
                            {
                                makeOrder = false;
                                menu = false;
                                receipt = true;
                                break;
                            }
                        }
                    }
                }
            }

            while (receipt)
            {
                for (int j = 0; j < cart.Length; j++)
                {
                    subtotal[j] = (menuPrice[j] * cart[j]);
                    total = total + subtotal[j];
                }
                Console.WriteLine("Here is your receipt: ");
                Console.WriteLine("Item             Quantity        Price       Subtotal");
                for (int i = 0; i < cart.Length; i++)
                {
                    if (cart[i] < cart.Length)
                    {
                        Console.WriteLine($"{menuItem[i]}        {cart[i]}          ${menuPrice[i]}         ${subtotal[i]}");
                    }
                }
                Console.WriteLine($"Total:                                       ${total}");
                Console.ReadLine();
            }
        }
    }
}
