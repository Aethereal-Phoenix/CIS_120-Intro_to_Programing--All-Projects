using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13__Quests
{
    internal class Item
    {
        // Private properties
        private string name;
        private string description;
        private int amount;

        // Public properties
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public int Amount
        {
            get { return amount; }
            set { amount = value < 0 ? 0 : value; }
        }

        // Methods
        public override string ToString()
        {
            return $"Name: {name}\nDescription: {description}\nCurrently Held: {amount}";
        }
    }
}
