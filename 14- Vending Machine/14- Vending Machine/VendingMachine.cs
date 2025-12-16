using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace _14__Vending_Machine
{
    class VendingMachine
    {
        // Private properties
        private List<Snack> snacks;
        private List<Snack> cart;
        private double revenue = 0.0;


        // Public Properties
        public List<Snack> Snacks
        {
            get { return snacks; }
            set { snacks = value; }
        }

        public List<Snack> Cart
        {
            get { return cart; }
            set { cart = value; }
        }

        public double Revenue
        {
            get { return revenue; }
        }

        // Methods
        public void AddSnack() // Adds a snack to the vending machine
        {
            Console.WriteLine("What snack would you like to add?\nPlease enter ann unused Vending Location to add the item.");
            ShowContents();
            string userResponse = Console.ReadLine().ToUpper();
            foreach (Snack snack in snacks)
            {
                if (snack.VendingNumber == userResponse) // Checks if the vending number is already in use
                {
                    Console.WriteLine("This vending number is already in use. Please try again.");
                    return;
                }
            }
            Console.WriteLine("What is the name of the snack?");
            string snackName = Console.ReadLine();
            foreach (Snack snack in snacks)
            {
                if (snack.SnackName == snackName) // Checks if the snack name is already in use
                {
                    Console.WriteLine("This snack name is already in use. Please try again.");
                    return;
                }
            }
            Console.WriteLine("What is the price of the snack?");
            double price = double.Parse(Console.ReadLine());
            Snack newSnack = new Snack(snackName, price, userResponse);
            snacks.Add(newSnack);
        } // Adds a snack to the vending machine

        public void RemoveSnack() // Removes a snack from the vending machine
        {
            Console.WriteLine("What snack would you like to remove? Please enter the Vending Number");
            ShowContents(); // Shows the current contents of the vendingMachine
            string userResponse = Console.ReadLine().ToUpper();
            foreach (Snack snack in snacks)
            {
                if (snack.VendingNumber == userResponse) // Checks for the vending number to remove
                {
                    Console.WriteLine("Are you sure you want to remove this snack? (Y/N)");
                    char confirmation = char.Parse(Console.ReadLine().ToUpper());
                    if (confirmation == 'Y') //Checks if the useris sure they want to remove the snack
                    {
                        if (cart.Contains(snack))
                        {
                            Console.WriteLine($"{snack} is in the current cart and can not be removed.");
                            break;
                        }
                        else
                        {
                            snacks.Remove(snack);
                            break;
                        }
                    }
                    else if (confirmation == 'N') 
                    {
                        Console.WriteLine("Snack removal cancelled.");
                        break;
                    }
                }
            }
        } // Removes a snack from the vending machine

        public int GetSnackQuant(Snack snack) // Gets the quantity of a snack
        {
            int quantity = 0;
            foreach (Snack snacky in cart)
            {
                if (snacky.SnackName == snack.SnackName)
                {
                    quantity++;
                }
            }
            return quantity;
        } // Gets the quantity of a snack

        public void ShowContents() // Displays the contents of the vending machine
        {
            Console.WriteLine($"{"Snack Name",-20} {"Price",-10} {"Vending Number",0}");
            foreach (Snack snack in Snacks)
            {
                Console.WriteLine(snack.ToString()); // Displays the snacks info
            }
        } // Displays the contents of the vending machine

        public void AddToCart() // Adds a snack to the cart
        {
            while (true)
            {
                bool snackFound = false;
                ShowContents();
                Console.WriteLine("What snack would you like to add to your cart? Please enter the Vending Number.\nType BACK to go back.");
                string userResponse = Console.ReadLine().ToUpper();
                for (int i = 0; i < snacks.Count; i++) // Itteraters through the cart
                {
                    if (userResponse == snacks[i].VendingNumber) // Checks the user response against the vending machine
                    {
                        cart.Add(snacks[i]);
                        Console.WriteLine($"You have added {snacks[i].SnackName} to your cart.");
                        Console.ReadLine();
                        Console.Clear();
                        snackFound = true;
                        break;
                    }
                }
                
                if (userResponse.ToUpper() == "BACK") // Checks the userResponse to see if the user wants to go to the main menu
                {
                    break;
                }

                if (!snackFound)
                {
                    Console.WriteLine("Invalid input. Please try again.");
                    Console.ReadLine();
                    Console.Clear();
                    continue;
                }
                break;
            }
        } // Adds a snack to the cart

        public void RemoveFromCart() // Removes a snack from the cart
        {
            while (true)
            {
                bool snackFound = false;
                Console.WriteLine("What snack would you like to remove from your cart? Please enter the Vending Number\nType BACK to go back.");
                ShowCart();
                string userResponse = Console.ReadLine().ToUpper();
                if (userResponse.ToUpper() == "BACK")
                {
                    break;
                }

                foreach (Snack snack in cart)
                {
                    if (snack.VendingNumber == userResponse)
                    {
                        cart.Remove(snack);
                        Console.WriteLine($"You have removed {snack.SnackName} from your cart.");
                        snackFound = true;
                        break;
                    }
                }

                if (!snackFound)
                {
                    Console.WriteLine("Invalid input. Please try again.");
                    Console.ReadLine();
                    Console.Clear();
                    continue;
                }
                break;
            }
        } // Removes a snack from the cart

        public void ShowCart() // Displays the contents of the cart
        {
            List<Snack> uniqueSnack = GetUniqueSnacks();
            double totalCartCost = 0.0;
            Console.WriteLine($"{"Snack Name",-20} {"Price",-10} {"Vending Number",0}");
            foreach (Snack snack in uniqueSnack)
            {
                int quantity = GetSnackQuant(snack);
                totalCartCost += snack.Price * quantity;
                Console.WriteLine($"{snack.ToString()} {quantity}");
                Console.WriteLine($"{"Total",-20} {totalCartCost,-10:C}");
            }
        } // Displays the contents of the cart

        private List<Snack> GetUniqueSnacks() // Method to make a list with each item being unique
        {
            List<Snack> uniqueSnacks = new List<Snack>();

           for ( int i = 0; i < cart.Count; i++)
           {
                bool isUnique = true;
                for (int j = 0; j < uniqueSnacks.Count; j++)
                {
                    if (cart[i].SnackName == uniqueSnacks[j].SnackName)
                    {
                        isUnique = false;
                        break;
                    }
                }

                if (isUnique)
                {
                    uniqueSnacks.Add(cart[i]);
                }
           }
           return uniqueSnacks;
        }

        public void Checkout() // Checks out the cart
        {
            foreach (Snack snack in cart)
            {
                revenue += snack.Price;
            }
            ShowCart();
            Console.WriteLine("Thank you for your purchase!");
            cart.Clear();
        } // Checks out the cart

        public bool IsAdmin() // Checks if the user is an admin
        {
            Console.WriteLine("Please enter the admin password:");
            Console.WriteLine("Hint: The password is 'admin123'");
            string password = Console.ReadLine();
            if (password == "admin123")
            {
                Console.WriteLine("Admin access granted.");
                return true;
            }
            else
            {
                Console.WriteLine("Invalid password. Access denied.");
                return false;
            }
        } // Checks if the user is an admin

        public void AdminAccess() // Admin access to the vending machine
        {
            bool accessGranted = IsAdmin();
            while (accessGranted)
            {
                Console.WriteLine("1. Add Snack to machine");
                Console.WriteLine("2. Remove Snack from machine");
                Console.WriteLine("3. View Revenue");
                Console.WriteLine("4. Exit Admin");
                int adminChoice = NumberCollect("Please enter your choice: ");
                switch (adminChoice)
                {
                    case 1:
                        AddSnack();
                        break;
                    case 2:
                        RemoveSnack();
                        break;
                    case 3:
                        Console.WriteLine($"Total Revenue: {revenue}");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    case 4:
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
                break;
            }
        } // Admin access to the vending machine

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
        } // Displays a string that was input and collects and returns an int

        public static void ShowMenu(VendingMachine vendingMachine, List<Snack> snacks, List<Snack> cart) // Displays the menu
        {
            Console.WriteLine("Welcome to the Vending Machine!");
            Console.WriteLine("1. View Snacks");
            Console.WriteLine("2. Add Snack");
            Console.WriteLine("3. Remove Snack");
            Console.WriteLine("4. Show Cart");
            Console.WriteLine("5. Checkout");
            Console.WriteLine("6. Exit");
            Console.WriteLine("7. Admin access");
            int userChoice = NumberCollect("Please enter your choice: "); // Calls the NumberCollect method to get user input
            switch (userChoice)
            {
                case 1:
                    vendingMachine.ShowContents();
                    Console.ReadLine();
                    Console.Clear();
                    break;
                case 2:
                    vendingMachine.AddToCart();
                    break;
                case 3:
                    vendingMachine.RemoveFromCart();
                    break;
                case 4:
                    vendingMachine.ShowCart();
                    Console.ReadLine();
                    Console.Clear();
                    break;
                case 5:
                    vendingMachine.Checkout();
                    Console.ReadLine();
                    Console.Clear();
                    break;
                case 6:
                    Console.WriteLine("Thank you for using the Vending Machine!");
                    break;
                case 7:
                    {
                        vendingMachine.AdminAccess();
                        break;
                    }
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        } // Displays the menu

        // Constructor
        public VendingMachine(List<Snack> snacks,List<Snack> cart)
        {
            this.snacks = new List<Snack>(snacks);
            this.cart = new List<Snack>();
        }
    }
}
