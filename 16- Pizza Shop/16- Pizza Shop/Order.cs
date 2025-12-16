using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16__Pizza_Shop
{
    internal class Order
    {
        // Private Properties
        private int orderNumber;
        private List<Pizza> pizzas = new List<Pizza>();

        // Public Properties
        public int OrderNumber
        {
            get { return orderNumber; }
            set { orderNumber = value; }
        }

        public List<Pizza> Pizzas
        {
            get { return pizzas; }
            set { pizzas = value; }
        }

        // Methods
        public override string ToString() // This method is used to display the order number and the pizzas in the order
        {
            return $"Order Number: \t{OrderNumber}\n\nPizzas:\n{ShowPizzas()}\nTotal: \t\t${CalculateTotal()}";
        }// End of ToString

        public string ShowPizzas() // This method is used to display the pizzas in the order
        {
            if (pizzas == null || !pizzas.Any())
            {
                return "None";
            }

            string pizzaDispay = "";
            foreach (Pizza pizza in pizzas)
            {
                pizzaDispay += pizza.ToString() + "\n";
            }
            Console.WriteLine("----------------------");
            return pizzaDispay;
        }// End of ShowPizzas

        public double CalculateTotal() // This method is used to calculate the total price of the order
        {
            double total = 0;
            foreach (Pizza pizza in pizzas)
            {
                total += pizza.CalculatePrice();
            }
            return total;
        }// End of CalculateTotal

        public void AddPizza(Pizza pizza) // This method is used to add a pizza to the order
        {
            pizzas.Add(pizza);
        }// End of AddPizza

        public void RemovePizza(Pizza pizza) // This method is used to remove a pizza from the order
        {
            pizzas.Remove(pizza);
        }// End of RemovePizza

        // Constructors
        public Order()
        {
            this.orderNumber = 0;
            this.pizzas = new List<Pizza>();
        }
        public Order(int orderNum, List<Pizza> pizza)
        {
            this.orderNumber = orderNum;
            this.pizzas = pizza;
        }

    }// Methods go above this line
}
