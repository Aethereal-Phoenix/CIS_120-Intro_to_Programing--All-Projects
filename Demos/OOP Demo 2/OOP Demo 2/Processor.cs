using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Demo_2
{
    class Processor
    {
        // Private properties
        private string name;
        private int primaryCores;
        private int secondaryCores;

        // Public properties
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int PrimaryCores
        {
            get { return primaryCores; }
            set { primaryCores = value; }
        }

        public int SecondaryCores
        {
            get { return secondaryCores; }
            set { secondaryCores = value; }
        }

        // Methods
        public int TotalCores()
        {
            return primaryCores + secondaryCores;
        }

    }
}
