using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Object_oriented_programing_demo
{
    class Cheeseburger
    {
        // Properties
        public int pattyNum;
        public string bunType;
        public bool toppings;
        public int rarity;

        // Static properties for the class
        public static string[] rarityText = { "Blue", "Rare", "Medium-Rare", "Medium", "Medium-Well", "Well" };

        // Methods
        public double GetPrice()
        {
            double pattyCost = .50;
            double bunCost = .10;
            double toppingsCost = .05;
            double taxRate = 0.0415;

            double price = (pattyCost * pattyNum) + bunCost; // Calculate base price
            price += toppings ? toppingsCost : 0; // Add toppings cost to price, if toppings is true, 0 if false

            double markUp = 2.75; // How much money we want to make

            price = price * (1 + markUp); // Add the markup in

            price += price * taxRate; // Add in text

            return price;
        }

        public void Cook()
        {
            if (rarity < 5)
            {
                rarity++;
            }
            else
            {
                rarity = 0;
            }
        }

        // constructor
        public Cheeseburger()
        {
            pattyNum = 1;
            bunType = "Sesame Seed";
            toppings = true;
            rarity = 3;
        }

        public Cheeseburger(int pattyNum, string bunType, bool toppings, int rarity)
        {
            this.pattyNum = pattyNum;
            this.bunType = bunType;
            this.toppings = toppings;
            this.rarity = rarity;
        }
    }
}
