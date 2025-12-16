using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace List_demo
{
    class Flight
    {
        // Private properties
        private Airport origin;
        private Airport destination;
        private DateTime departureTime;
        private DateTime arrivalTime;
        private string flightNum;
        private string status;
        private Plane airplane;

        // Static properties
        public static string[] statusOptions = { "Delayed", "On Time", "Cancelled", "Early" };

        // Public properties

        public Airport Origin
        {
            get { return origin; }
        }

        public Airport Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        public DateTime DepartureTime
        {
            get { return departureTime; }
            set { departureTime = value; }
        }

        public DateTime ArrivalTime
        {
            get { return arrivalTime; }
            set { arrivalTime = value; }
        }

        public string FlightNum
        {
            get { return flightNum; }
        }

        public string Status
        {
            get { return status; }
            set { status = statusOptions.Contains(value) ? value: status ; }
        }

        public Plane Airplane
        {
            get { return airplane; }
            set { airplane = value; }
        }

        // Methods

        public override string ToString()
        {
            return $"{origin} to {destination}";
        }

        public void UpdateDepature(int minutes)
        {
            if (minutes < 0)
            {
                status = statusOptions[3]; // Flight is early
            }
            else
            {
                status = statusOptions[0]; // Flight is late/delayed
            }

            // Use AddMinutesa() method of DateTime class to update depatureTime
            departureTime = departureTime.AddMinutes(minutes);
            arrivalTime = arrivalTime.AddMinutes(minutes);
        }

        // Constructors
        public Flight(Airport origin, Airport destination, DateTime departureTime, DateTime arrivalTime, string status, string flightNum, Plane airplane)
        {
            this.origin = origin;
            this.destination = destination;
            this.departureTime = departureTime;
            this.arrivalTime = arrivalTime;
            this.status = status;
            this.flightNum = flightNum;
            this.airplane = airplane;
        }
    }
}
