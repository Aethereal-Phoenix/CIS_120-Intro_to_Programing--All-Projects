namespace OOP_Demo_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create a laptop object
            Laptop laptop = new Laptop();

            // Set the properties
            laptop.Brand = "Apple";
            laptop.OS = "MacOS";
            laptop.RAM = 64;
            laptop.BatteryLife = 960;
            laptop.BatteryRemaining = 589;
            laptop.DisplaySize = 14;
            laptop.CPU = new Processor
            {
                // Creating processor object on the fly
                Name = "M4 Pro",
                PrimaryCores = 10,
                SecondaryCores = 4
            };

            // Run the display specs method
            laptop.DisplaySpec();

            // Check the battery
            Console.WriteLine(laptop.BatteryPerc());

            // Run the update battery method
            laptop.UpdateBattery(-180);

            // Run the ToString method
            Console.WriteLine(laptop);

            // Check the battery
            Console.WriteLine(laptop.BatteryPerc() + "%");

        }
    }
}
