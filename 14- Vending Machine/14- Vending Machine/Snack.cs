using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace _14__Vending_Machine
{
    class Snack
    {
        // Private Properties
        private string snackName;
        private double price;
        private string vendingNumber;
        
        // Public Properties
        public string SnackName
        {
            get { return snackName; }
        }

        public double Price
        {
            get { return price; }
        }

        public string VendingNumber
        {
            get { return vendingNumber; }
        }

        // Constructor
        public Snack(string snackName, double price, string vendingNumber)
        {
            this.snackName = snackName;
            this.price = price;
            this.vendingNumber = vendingNumber;
        }

        // Methods
        public override string ToString()
        {
            return $"{snackName,-20} {price,-10:C} {vendingNumber,0}";
        }
    }
}
