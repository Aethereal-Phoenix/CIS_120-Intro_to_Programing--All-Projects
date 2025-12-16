using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace _16__Pizza_Shop
{
    internal class OrderHelper
    {
        public static List<Order> ImportOrders(string file)
        {
            // Create a list of orders
            List<Order> orders = new List<Order>();

            // Check to see if the file exists
            {
                if (!File.Exists(file))
                {
                    // Create the file
                    using (StreamWriter writer = new StreamWriter(file));
                }

                // Read in the data using StreamReader
                using(StreamReader reader = new StreamReader(file))
                {
                    bool isFirstLine = true;
                    while (!reader.EndOfStream)
                    {
                        // Read a line from the file
                        string line = reader.ReadLine();
                        if (isFirstLine)
                        {
                            isFirstLine = false;
                            continue; // Skip the first line
                        }


                        // Convert each item in the line to an element in an array
                        string[] lineData = line.Split(",");

                        // Conver OrderID to an int
                        int orderNumData = int.Parse(lineData[0]);

                        // Convert Toppings string to a boolean array
                        bool[] toppingsData = new bool[4];
                        for (int i = 3; i < lineData.Length; i++)
                        {
                            if (lineData[i] == "True" || lineData[i] == "\"True")
                            {
                                toppingsData[i - 3] = true;
                            }
                            else if (lineData[i] == "False" || lineData[i] == "False\"")
                            {
                                toppingsData[i - 3] = false;
                            }
                        }

                        // Convert Size to string
                        string sizeData = lineData[1];

                        // Convert Crust to string
                        string crustData = lineData[2];



                        // Create a new pizza object
                        List<Pizza> pizzas = new List<Pizza>();
                        Pizza pizza = new Pizza
                        {
                            OrderID = orderNumData,
                            Size = sizeData,
                            Crust = crustData,
                            Toppings = toppingsData
                        };

                        Order assignOrder = null;
                        Order newOrder = new Order();
                        foreach (Order order in orders)
                        {
                            if (order == null)
                            {
                                newOrder.OrderNumber = orderNumData;
                                newOrder.Pizzas = pizzas;
                                assignOrder = newOrder;
                            }
                            else if (order.OrderNumber == pizza.OrderID)
                            {
                                // Add the pizza to the order
                                order.AddPizza(pizza);
                            }
                            else
                            {
                                newOrder.OrderNumber = orderNumData;
                                newOrder.Pizzas = pizzas;
                                assignOrder = newOrder;
                            }
                        }

                        // Add the order to the list of orders
                        orders.Add(assignOrder);

                        // Confirmation message in debug terminal
                        Debug.WriteLine($"Order Number: {orderNumData} has been added to the list of orders.");
                    }
                }
                // Rerturn the list of orders
                return orders;
            }
        }
        public static string SerializeOrder(Order order)
        {
            string serializedOrder = "";
            // Create a string to hold the serialized order
            foreach (Pizza pizza in order.Pizzas)
            {
                serializedOrder += $"{order.OrderNumber}, {pizza.PizzaDetails}\n";
            }
            return serializedOrder;
        }

        public static List<Order> AddOrder(Order newOrder, string file)
        {
            // Get the list of existing books from the file
            List<Order> orders = ImportOrders(file);

            // Setup a writer to write to the file
            using (StreamWriter writer = new StreamWriter(file))
            {
                // Add the new order to the list of orders
                orders.Add(newOrder);

                //Write each order to our order list
                foreach(Order order in orders)
                {
                    writer.WriteLine(SerializeOrder(order));
                    Debug.WriteLine($"Order Number: {order.OrderNumber} has been added to the list of orders.");
                }
                Debug.WriteLine($"Order Number: {newOrder.OrderNumber} has been added to the list of orders.");
            }
            // Return the serialized order
            return orders;
        }

        public static List<Order> UpdateList (string file, List<Order> orders)
        {
            // Setup a writer to write to the file
            using (StreamWriter writer = new StreamWriter(file))
            {
                //Write each order to our order list
                foreach (Order order in orders)
                {
                    writer.WriteLine(SerializeOrder(order));
                    Debug.WriteLine($"Order Number: {order.OrderNumber} has been added to the list of orders.");
                }
            }
            // Return the serialized order
            return orders;
        }
    }// Methods go above this line
}
