using System.Buffers;

namespace List_demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Set up starting planes
            Plane plane1 = new Plane("Boeing 747", 83, 27, 12);
            Plane plane2 = new Plane("Fairchild Republic A10", 1, 0, 0);
            Plane plane3 = new Plane("Boeing 757", 47, 21, 13);
            Plane plane4 = new Plane("Boeing 787", 420, 69, 13);

            List<Plane> planes = new List<Plane>();
            planes.Add(plane1);
            planes.Add(plane2);
            planes.Add(plane3);
            planes.Add(plane4);

            // Setup starting airports
            Airport airport1 = new Airport("WHT", "Jefferson City", "MO");
            Airport airport2 = new Airport("XNA", "Fayetteville", "AR");
            Airport airport3 = new Airport("SGF", "Springfield", "MO");
            Airport airport4 = new Airport("DFW", "Dallas", "TX");
            Airport airport5 = new Airport("LAX", "Los Angeles", "CA");

            List<Airport> airports = new List<Airport>();
            airports.Add(airport1);
            airports.Add(airport2);
            airports.Add(airport3);
            airports.Add(airport4);
            airports.Add(airport5);

            // Setup starting flights
            Flight flight1 = new Flight(airport1, airport2, DateTime.Parse("5/1/2025 06:30:00"), DateTime.Parse("5/1/2025 09:30:00"), Flight.statusOptions[1], "SD420", plane1);
            Flight flight2 = new Flight(airport3, airport4, DateTime.Parse("5/3/2025 11:30:00"), DateTime.Parse("5/3/2025 18:30:00"), Flight.statusOptions[1], "SD400", plane2);
            Flight flight3 = new Flight(airport5, airport2, DateTime.Parse("5/7/2025 06:00:00"), DateTime.Parse("5/7/2025 13:45:00"), Flight.statusOptions[1], "SD410", plane1);

            List<Flight> flights = new List<Flight>();
            flights.Add(flight1);
            flights.Add(flight2);
            flights.Add(flight3);

            while (true)
            {
                string operation = Menu();

                if (operation == "4")
                {
                    break; // End the program
                }
                else if (operation == "1")
                {
                    flights.Add(AddFlight(airports, planes));
                }
                else if (operation == "2")
                {
                    flights.Remove(SelectFlight(flights));
                }
                else if (operation == "3")
                {
                    flights = EditFlight(flights);
                }
            }
        }
        // Methods
        public static string Menu()
        {
            string userChoice = "";
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Airport program. Please choose an option:\n1- Add Flight\n2- Remove Flight\n3- View/Edit Flight\n4- Exit");
                userChoice = Console.ReadLine();
                string[] validChoices = { "1", "2", "3", "4" };

                if (validChoices.Contains(userChoice))
                {
                    break;
                }
            }
            return userChoice;
        }

        public static Flight AddFlight(List<Airport> airports, List<Plane> planes)
        {
            Console.WriteLine("Currently Assigning: Origin");
            Airport origin = SelectAirport(airports);

            Console.WriteLine("Currently Assigning: Destination");
            Airport destination = SelectAirport(airports);

            Console.WriteLine("Currently Assigning: Departure Time");
            DateTime departure = GetTime();

            Console.WriteLine("Currently Assigning: Arrival Time");
            DateTime arrival = GetTime();

            Console.WriteLine("Currently Assigning: FLight Number");
            string flightNum = Console.ReadLine();

            Random random = new Random();
            int index = random.Next(0, planes.Count);

            Plane airplane = planes[index];
            Console.WriteLine($"Assigned Plane: {airplane}");

            Console.WriteLine("Plane Succesfully added, press enter to return to menu");
            Console.ReadLine();

            return new Flight(origin, destination, departure, arrival, Flight.statusOptions[1], flightNum, airplane);


        }

        public static Airport SelectAirport(List<Airport> airports)
        {
            while (true)
            {
                Console.WriteLine("Please enter the code for the desired aitrport");

                foreach (Airport airport in airports)
                {
                    Console.WriteLine(airport);
                }

                string code = Console.ReadLine();

                foreach (Airport airport in airports)
                {
                    if (airport.Code.ToLower() == code.ToLower())
                    {
                        return airport;
                    }
                    else
                    {
                        Console.Clear();
                    }
                }
            }
        }

        public static DateTime GetTime()
        {
            while (true)
            {
                Console.WriteLine("PLease enter date and time in this format\n MM/DD/YYYY HH:MM:SS");
                string inputTime = Console.ReadLine();

                DateTime dateTime;

                if (DateTime.TryParse(inputTime, out dateTime))
                {
                    return dateTime;
                }
                else
                {
                    Console.Clear();
                }
            }
        }

        public static Flight SelectFlight(List<Flight> flights)
        {
            while (true)
            {
                Console.WriteLine("Enter a flight number to select a flight:");
                foreach (Flight flight in flights)
                {
                    Console.WriteLine($" {flight.FlightNum}- {flight}")
                }
                string num = Console.ReadLine();

                foreach (Flight flight in flights)
                {
                    if (flight.FlightNum.ToLower() == num.ToLower())
                    {
                        return flight;
                    }
                }
                Console.Clear();
            }
        }

        public static List<Flight> EditFlight(List<Flight> flights)
        {
                Flight selectedFlight = SelectFlight(flights);
                Console.WriteLine("Please enter number of minutes to adjust flight:");
                int minutes = int.Parse(Console.ReadLine());

                foreach (Flight flight in flights)
                {
                    if (selectedFlight == flight)
                    {
                        flight.UpdateDepature(minutes);
                        break;
                    }
                }
            return flights;
        }
    } // Methods go above this line
}
