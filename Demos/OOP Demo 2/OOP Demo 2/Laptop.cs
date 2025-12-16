using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Demo_2
{
    internal class Laptop : Computer
    {
        // Private properties
        private int displaySize; // in Inches
        private double batteryLife; // In minutes
        private double batteryRemaining; // in minutes

        // Public Properties
        public int DisplaySize
        {
            get { return displaySize; }
            set { displaySize = value; }
        }

        public double BatteryLife
        {
            get { return batteryLife; }
            set { batteryLife = value; }
        }

        public double BatteryRemaining
        {
            get { return batteryRemaining; }
            set { batteryRemaining = value; }
        }

        public override void DisplaySpec()
        {
            base.DisplaySpec();
            Console.WriteLine($"Screen size: {displaySize} in\nBattery Life: {batteryLife / 60} hours");
        }
        
        public double BatteryPerc()
        {
            return Math.Round(((batteryRemaining / batteryLife) * 100), 2);
        }

        public void UpdateBattery(int amount)
        {
            batteryRemaining += amount;
        }

        public override string ToString()
        {
            return $"{Brand}- {CPU.Name}";
        }
    }
}
