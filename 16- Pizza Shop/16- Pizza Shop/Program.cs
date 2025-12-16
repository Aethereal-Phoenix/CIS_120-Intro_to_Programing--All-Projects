using System.Data;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Reflection.Metadata.Ecma335;

namespace _16__Pizza_Shop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Make a list of orders
            List<Order> orders = new List<Order>();

            // Make a list of Pizzas
            List<Pizza> pizzas = new List<Pizza>();

            // Make an empty string for the file lcoations
            string file = "";

            //Test Pizzas manually initialized
            Pizza pizza1 = new Pizza(Pizza.sizeOptions[0], Pizza.crustOptions[0], new bool[] { true, false, false, false });
            Pizza pizza2 = new Pizza(Pizza.sizeOptions[1], Pizza.crustOptions[1], new bool[] { false, true, true, false });
            Pizza pizza3 = new Pizza(Pizza.sizeOptions[2], Pizza.crustOptions[0], new bool[] { true, true, false, true });
            Pizza pizza4 = new Pizza(Pizza.sizeOptions[0], Pizza.crustOptions[1], new bool[] { false, false, true, true });
            Pizza pizza5 = new Pizza(Pizza.sizeOptions[1], Pizza.crustOptions[0], new bool[] { true, true, true, false });
            Pizza pizza6 = new Pizza(Pizza.sizeOptions[2], Pizza.crustOptions[1], new bool[] { false, true, true, true });
            Pizza pizza7 = new Pizza(Pizza.sizeOptions[0], Pizza.crustOptions[0], new bool[] { true, true, false, false });
            Pizza pizza8 = new Pizza(Pizza.sizeOptions[1], Pizza.crustOptions[1], new bool[] { false, false, true, false });
            Pizza pizza9 = new Pizza(Pizza.sizeOptions[2], Pizza.crustOptions[0], new bool[] { true, false, false, true });
            Pizza pizza10 = new Pizza(Pizza.sizeOptions[2], Pizza.crustOptions[1], new bool[] { true, true, true, true });

            ////Pizza lists manually initialized
            //List<Pizza> pizzaList1 = new List<Pizza>();
            //pizzaList1.Add(pizza1);

            //List<Pizza> pizzaList2 = new List<Pizza>();
            //pizzaList2.Add(pizza2);
            //pizzaList2.Add(pizza3);

            //List<Pizza> pizzaList3 = new List<Pizza>();
            //pizzaList3.Add(pizza4);
            //pizzaList3.Add(pizza5);
            //pizzaList3.Add(pizza6);

            //List<Pizza> pizzaList4 = new List<Pizza>();
            //pizzaList4.Add(pizza7);
            //pizzaList4.Add(pizza8);
            //pizzaList4.Add(pizza9);
            //pizzaList4.Add(pizza10);

            ////Test Orders manually initialized
            //Order order1 = new Order();
            //order1.OrderNumber = 1;
            //order1.Pizzas = pizzaList1;

            //Order order2 = new Order();
            //order2.OrderNumber = 2;
            //order2.Pizzas = pizzaList2;

            //Order order3 = new Order();
            //order3.OrderNumber = 3;
            //order3.Pizzas = pizzaList3;

            //Order order4 = new Order();
            //order4.OrderNumber = 4;
            //order4.Pizzas = pizzaList4;

            //// Add test orders to the list of orders
            //orders.Add(order1);
            //orders.Add(order2);
            //orders.Add(order3);
            //orders.Add(order4);



            // The functional program
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Welcome to Tav's Pizza Pavillion.\nThe greatest pizza in all of Baldurs Gate.");
                Console.WriteLine("Here are your options.\n1) New Order\n2) Edit Order\n3) File location\n4) Check out\n5) Exit");
                string choice = Console.ReadLine();

                string[] validOptions = { "1", "2", "3", "4", "5" };

                if (validOptions.Contains(choice)) // Checls if user input is valid
                {
                    if (choice == "5") // Exits the program
                    {
                        break;
                    }
                    else if (choice == "1") // Creates a new order
                    {
                        Console.Clear();
                        if (file == "")
                        {
                            continue;
                        }

                        orders.Add(OrderMaker(orders));
                    }
                    else if (choice == "2") // Edits an existing order
                    {
                        Console.Clear();
                        EditOrders(orders);
                        OrderHelper.UpdateList(file, orders);
                    }
                    else if (choice == "3") // Sets the file location
                    {
                        Console.Clear();
                        file = ChooseFile();
                        if (file == "")
                        {
                            Console.WriteLine("Please enter a valid file path.");
                            continue;
                        }
                        else
                        {
                            Console.WriteLine($"The file path is {file}");
                            orders = OrderHelper.ImportOrders(file); // ALS
                        }
                    }
                    else if (choice == "4") // Checks out an order
                    {
                        Console.Clear();
                        Console.WriteLine("Please enter the order number you would like to check out:");
                        int orderNumInput = 0;
                        foreach (Order order in orders) // Shows all the order numbers
                        {
                            Console.WriteLine(order.OrderNumber);
                        }
                        orderNumInput = int.TryParse(Console.ReadLine(), out orderNumInput) ? orderNumInput : -1;
                        if (orderNumInput == -1)
                        {
                            Console.WriteLine("Please enter a valid order number.");
                            continue;
                        }
                        else
                        {
                            foreach (Order order in orders)
                            {
                                if (order.OrderNumber == orderNumInput)
                                {
                                    Receipt(order);
                                    Console.ReadLine();
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        continue;
                    }
                }
            }
        }// End of the functional program

        // Methods
        public static string ChooseFile() // Prompts the user for a file path
        {
            Console.WriteLine("Please paste the file path you would like to use:");
            return Console.ReadLine();
        }// End ChooseFile

        public static Pizza NewPizza() // Prompts the user for pizza information
        {
            Console.Clear();
            string pizzaSize = Pizza.PizzaSize();
            string pizzaCrust = Pizza.CrustType();
            bool[] pizzaToppings = new bool[4];
            pizzaToppings = Pizza.ToppingSelect();
            Pizza pizza = new Pizza(pizzaSize, pizzaCrust, pizzaToppings);
            return pizza;
        }// End PizzaMaker

        public static Order OrderMaker(List<Order> orders) // Prompts the user for order information
        {
            Console.Clear();
            Order order = new Order();
            List<Pizza> pizzas = new List<Pizza>();
            Pizza newPizza = new Pizza();
            Console.WriteLine("Please enter the pizza information:");
            while (true)
            {
                newPizza = NewPizza();
                pizzas.Add(newPizza);
                Console.WriteLine("Would you like to add another pizza?\n1) Yes\n2) No");
                string addPizza = Console.ReadLine();
                string[] validAddPizza = { "1", "2" };
                if (validAddPizza.Contains(addPizza))
                {
                    if (addPizza == "1")
                    {
                        Console.Clear();
                        continue;
                    }
                    else if (addPizza == "2")
                    {
                        Console.Clear();
                        order.Pizzas = pizzas;
                        order.OrderNumber = MakeOrderNum(orders);
                        return order;
                    }
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Please enter a valid option.");
                    Console.ReadLine();
                    Console.Clear();
                    continue;
                }
            }
        }// End OrderMaker

        public static void ViewOrders(List<Order> orders) // Displays the orders in the list
        {
            foreach (Order order in orders)
            {
                Console.WriteLine(order.ToString());
            }
        }// End ViewOrders

        public static void EditOrders(List<Order> orders) // Prompts the user for an order number and edits the order
        {
            Console.Clear();
            int orderNumInput = 0;
            int[] orderNum = new int[orders.Count];
            for (int i = 0; i < orders.Count; i++)
            {
                orderNum[i] = orders[i].OrderNumber;
            }
            ViewOrders(orders);
            Console.WriteLine("Please enter the order number you would like to edit:");
            orderNumInput = int.TryParse(Console.ReadLine(), out orderNumInput) ? orderNumInput : 0;
            Console.Clear();

            if (orderNum.Contains(orderNumInput))
            {
                for (int i = 0; i < orders.Count; i++)
                {
                    if (orders[i].OrderNumber == orderNumInput)
                    {
                        Console.WriteLine(orders[i].ToString());
                        Console.WriteLine("What would you like to do?\n1) Edit Pizza\n2) Remove Pizza\n3) Add Pizza");
                        string editChoice = Console.ReadLine();
                        string[] validEditChoice = { "1", "2", "3" };
                        if (validEditChoice.Contains(editChoice))
                        {
                            if (editChoice == "1")
                            {
                                Console.WriteLine("Please enter the pizza number you would like to edit:");
                                for (int j = 0; j < orders[i].Pizzas.Count; j++)
                                {
                                    Console.WriteLine($"{j + 1}) {orders[i].Pizzas[j].ToString()}");
                                }
                                int pizzaNumInput = int.TryParse(Console.ReadLine(), out pizzaNumInput) ? pizzaNumInput : -1;
                                pizzaNumInput -= 1;
                                Console.Clear();
                                if (pizzaNumInput >= 0 && pizzaNumInput < orders[i].Pizzas.Count)
                                {
                                    EditPizza(orders[i].Pizzas[pizzaNumInput]);
                                }
                                else
                                {
                                    Console.WriteLine("Invalid pizza number.");
                                    Console.ReadLine();
                                    Console.Clear();
                                    continue;
                                }
                            }
                            else if (editChoice == "2")
                            {
                                Console.WriteLine("Please enter the pizza number you would like to remove:");
                                for (int j = 0; j < orders[i].Pizzas.Count; j++)
                                {
                                    Console.WriteLine($"{j + 1}) {orders[i].Pizzas[j].ToString()}");
                                }
                                int pizzaNumInput = int.TryParse(Console.ReadLine(), out pizzaNumInput) ? pizzaNumInput : -1;
                                pizzaNumInput -= 1;
                                Console.Clear();
                                if (pizzaNumInput >= 0 && pizzaNumInput < orders[i].Pizzas.Count)
                                {
                                    orders[i].RemovePizza(orders[i].Pizzas[pizzaNumInput]);
                                }
                                else
                                {
                                    Console.WriteLine("Invalid pizza number.");
                                    Console.ReadLine();
                                    Console.Clear();
                                    continue;
                                }
                            }
                            else if (editChoice == "3")
                            {
                                Pizza pizza = NewPizza();
                                orders[i].AddPizza(pizza);
                            }
                        }
                    }
                }
            }
        }// End EditOrders

        public static void EditPizza(Pizza pizza) // Prompts the user to edit pizza information
        {
            Console.WriteLine(pizza.ToString());
            Console.WriteLine("What would you like to do?\n1) Edit Size\n2) Edit Crust\n3) Edit Toppings");
            int pizzaEditChoice = int.TryParse(Console.ReadLine(), out pizzaEditChoice) ? pizzaEditChoice : 0;
            string[] validPizzaEditChoice = { "1", "2", "3" };
            Console.Clear();
            if (validPizzaEditChoice.Contains(pizzaEditChoice.ToString()))
            {
                if (pizzaEditChoice == 1)
                {
                    pizza.Size = Pizza.PizzaSize();
                    Console.Clear();
                }
                else if (pizzaEditChoice == 2)
                {
                    pizza.Crust = Pizza.CrustType();
                    Console.Clear();
                }
                else if (pizzaEditChoice == 3)
                {
                    pizza.Toppings = Pizza.ToppingSelect();
                    Console.Clear();
                }
            }
        }// End EditPizza

        public static int MakeOrderNum(List<Order> orders) // Generates a random order number
        {
            Random random = new Random();
            int orderNum = random.Next(1, 1000);
            foreach (Order order in orders)
            {
                if (order.OrderNumber == orderNum)
                {
                    orderNum = random.Next(1, 1000);
                }
            }
            return orderNum;
        }// End MakeOrderNum

        public static void Receipt(Order order) // Displays the receipt for the order
        {
            double total = 0;
            Console.Clear();
            Console.WriteLine("Receipt");
            Console.WriteLine($"Order Number: {order.OrderNumber}");
            Console.WriteLine("Pizzas:");
            foreach (Pizza pizza in order.Pizzas)
            {
                Console.WriteLine(pizza.ToString());
            }
            Console.WriteLine($"Total: \t\t${order.CalculateTotal()}");
            Console.WriteLine("Thank you for your order!");
            Console.WriteLine("Press any key to continue...");
        }// End Receipt
    }// Methods go above this line
}// Final version to be turned in
