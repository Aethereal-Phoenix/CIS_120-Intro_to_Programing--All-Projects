using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace List_demo
{
    class Airport
    {
        private string code;
        private string city;
        private string state;

        // Public Properties
        public string Code
        {
            get { return code; }
        }

        public string City
        {
            get { return city; }
        }

        public string State
        {
            get { return state; }
        }


        // Methods

        public override string ToString()
        {
            return $"{city} ({code})";
        }

        // Constructor
        public Airport(string code, string city, string state)
        {
            this.code = code;
            this.city = city;
            this.state = state;
        }
    }
}
