using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Files_Demo
{
    internal class Author
    {
        // Private properties
        private string firstName;
        private string lastName;

        // Public properties
        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

        // Methods
        public override string ToString()
        {
            return $"{firstName} {lastName}";
        }
    }
}
