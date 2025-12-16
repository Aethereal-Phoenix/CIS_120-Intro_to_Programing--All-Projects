using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16__Pizza_Shop
{
    internal class Pizza
    {
        // Private Properties
        private int orderID;
        private string size;
        private string crust;
        private bool[] toppings = new bool[4];

        // Static properties
        public static string[] sizeOptions = { "Small", "Medium", "Large" };
        public static string[] crustOptions = { "Hand-Tossed", "Pan" };
        public static string[] toppingOptions = { "Pepperoni", "Mushrooms", "Sausage", "Pineapple" };

        // Public Properties
        public string Size
        {
            get { return size; }
            set { size = sizeOptions.Contains(value) ? value : size; }
        }

        public string Crust
        {
            get { return crust; }
            set { crust = crustOptions.Contains(value) ? value : crust; }
        }

        public bool[] Toppings
        {
            get { return toppings; }
            set { toppings = value; }
        }

        public int OrderID
        {
            get { return orderID; }
            set { orderID = value; }
        }

        // Methods
        public override string ToString() // Overrride the ToString to display piza details
        {
            return $"Size: \t\t{Size}\nCrust: \t\t{Crust}\nToppings: \t{ShowToppings()}\n\t\t${CalculatePrice()}\n";
        }// End ToString

        public string PizzaDetails() // Display pizza details in a different format
        {
            return $"{Size}, {Crust}, {TFToopings()}";
        }// End PizzaDetails

        public string ShowToppings() // Display the toppings
        {
            string toppingDisplay = "";
            for (int i = 0; i < toppings.Length; i++)
            {
                if (toppings[i] == true)
                {
                    toppingDisplay += toppingOptions[i];

                    // Check if there is another topping set to true after the current one
                    bool hasMoreToppings = false;
                    for (int j = i + 1; j < toppings.Length; j++)
                    {
                        if (toppings[j] == true)
                        {
                            hasMoreToppings = true;
                            break;
                        }
                    }

                    if (hasMoreToppings)
                    {
                        toppingDisplay += ", ";
                    }
                }
            }
            return toppingDisplay;
        }// End ShowToppings

        public string TFToopings() // Display the toppings as true or false
        {
            string toppingDisplay = "";
            for (int i = 0; i < toppings.Length; i++)
            {
                if (toppings[i] == true)
                {
                    toppingDisplay += "True";
                }
                else
                {
                    toppingDisplay += "False";
                }

                if (i != toppings.Length - 1)
                {
                    toppingDisplay += ", ";
                }
            }
            return toppingDisplay;
        }// End TFToopings

        public double CalculatePrice() // Calculate the price of the pizza based on size and toppings
        {
            double sizeModifier = 0;
            if (Size == "Small")
            {
                sizeModifier = 1.0;
            }
            else if (Size == "Medium")
            {
                sizeModifier = 1.25;
            }
            else if (Size == "Large")
            {
                sizeModifier = 1.5;
            }

            int toppingCount = 0;
            foreach (bool topping in Toppings)
            {
                if (topping)
                {
                    toppingCount++;
                }
            }
            return (5 + .5 * (toppingCount)) * sizeModifier;
        }// End CalculatePrice

        public static string PizzaSize() // Ask the user for the size of the pizza
        {
            while (true)
            {
                Console.WriteLine("What size will the pizza be?\n1) Small\n2) Medium\n3) Large");
                string choice = Console.ReadLine();
                Console.Clear();

                string[] validOption = { "1", "2", "3", "4" };

                if (validOption.Contains(choice))
                {
                    if (choice == "1")
                    {
                        return Pizza.sizeOptions[0];
                    }
                    else if (choice == "2")
                    {
                        return Pizza.sizeOptions[1];
                    }
                    else if (choice == "3")
                    {
                        return Pizza.sizeOptions[2];
                    }
                }
                else
                {
                    continue;
                }
            }
        } // End PizzaSize

        public static string CrustType() // Ask the user for the type of crust
        {
            while (true)
            {
                Console.WriteLine("What type of crust will the pizza have?\n1) Hand-Tossed\n2) Pan");
                string choice = Console.ReadLine();
                Console.Clear();

                string[] validOption = { "1", "2", "3" };

                if (validOption.Contains(choice))
                {
                    if (choice == "1")
                    {
                        return Pizza.crustOptions[0];
                    }
                    else if (choice == "2")
                    {
                        return Pizza.crustOptions[1];
                    }
                }
                else
                {
                    continue;
                }
            }
        }// End Crust Type

        public static bool[] ToppingSelect() // Ask the user for the toppings on the pizza
        {
            bool[] toppingsBool = new bool[Pizza.toppingOptions.Length];
            while (true)
            {
                Console.WriteLine("What sort of toppings are on the pizza.");
                Console.WriteLine("1) Pepperoni\n2) Mushrooms\n3) Sausage\n4) Pineapple\n5) Exit");
                int.TryParse(Console.ReadLine(), out int choice);
                choice -= 1;
                Console.Clear();

                if (choice == Pizza.toppingOptions.Length) // Exit option
                {
                    return toppingsBool;
                }

                if (choice >= 0 && choice < Pizza.toppingOptions.Length) // Valid topping choice
                {
                    if (toppingsBool[choice])
                    {
                        Console.WriteLine($"{Pizza.toppingOptions[choice]} is already selected.");
                    }
                    else
                    {
                        toppingsBool[choice] = true;
                        Console.WriteLine($"{Pizza.toppingOptions[choice]} has been added.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }

                Console.WriteLine("Would you like to add another topping?\n1) Yes\n2) No");
                string addTopping = Console.ReadLine();
                Console.Clear();
                string[] validAddTopping = { "1", "2" };
                if (validAddTopping.Contains(addTopping))
                {
                    if (addTopping == "1")
                    {
                        continue;
                    }
                    else if (addTopping == "2")
                    {
                        Console.WriteLine("You have selected the following toppings:");
                        for (int i = 0; i < toppingsBool.Length; i++)
                        {
                            if (toppingsBool[i] == true)
                            {
                                Console.WriteLine(toppingOptions[i]);
                            }
                        }
                        Console.WriteLine("Would you like to remove a topping?\n1) Yes\n2) No");
                        int.TryParse(Console.ReadLine(), out int removeTopping);
                        Console.Clear();
                        string[] validRemoveTopping = { "1", "2" };
                        if (validRemoveTopping.Contains(removeTopping.ToString()))
                        {
                            if (removeTopping == 1)
                            {
                                Console.WriteLine("What topping would you like to remove?");
                                for (int i = 0; i < toppingsBool.Length; i++)
                                {
                                    if (toppingsBool[i] == true)
                                    {
                                        Console.WriteLine($"{i + 1}) {toppingOptions[i]}");
                                    }
                                }
                                int.TryParse(Console.ReadLine(), out int removeChoice);
                                Console.Clear();
                                removeChoice--;
                                if (removeChoice >= 0 && removeChoice < toppingsBool.Length)
                                {
                                    toppingsBool[removeChoice] = false;
                                    Console.WriteLine($"{toppingOptions[removeChoice]} has been removed.");
                                    continue;
                                }
                                else
                                {
                                    Console.WriteLine("Invalid choice. Please try again.");
                                    Console.ReadLine();
                                    Console.Clear();
                                    continue;
                                }
                            }
                            else if (removeTopping == 2)
                            {
                                continue;
                            }
                        }
                        return toppingsBool;
                    }
                }
                else
                {
                    continue;
                }
            }
        }// End ToppingSelect

        // Constructor
        public Pizza() // Default constructor
        {
            this.size = "Medium";
            this.crust = "Hand-Tossed";
            this.toppings = null;
        }

        public Pizza(string size, string crust, bool[] toppings) // Constructor with paramaeters
        {
            this.size = size;
            this.crust = crust;
            this.toppings = toppings;
        }

        public Pizza(int orderID, string size, string crust, bool[] toppings) // Constructor with parameters
        {
            this.orderID = orderID;
            this.size = size;
            this.crust = crust;
            this.toppings = toppings;
        }
    }//Methods 
}
