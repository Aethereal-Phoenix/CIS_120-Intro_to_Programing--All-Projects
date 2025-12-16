using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace List_demo
{
    class Plane
    {
        // Private Properties
        private string model;
        private int economySeats;
        private int bussinessSeats;
        private int crew;

        // Public Properties
        public string Model
        {
            get { return model; }
            set { model = value; }
        }

        public int EconomySeats
        {
            get { return economySeats; }
            set { economySeats = value; }
        }

        public int BussinessSeats
        {
            get { return economySeats; }
            set { economySeats = value; }
        }

        public int creq
        {
            get { return crew; }
            set { crew = value; }
        }

        // Constructors
        public Plane(string model, int economySeats, int bussinessSeats, int crew)
        {
            this.model = model;
            this.economySeats = economySeats;
            this.bussinessSeats = bussinessSeats;
            this.crew = crew;
        }

        // Methods
        public override string ToString()
        {
            return $"{model}- {economySeats + bussinessSeats} seats";
        }
    }
}
