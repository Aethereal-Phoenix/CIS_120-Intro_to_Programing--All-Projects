using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Demo_2
{
    internal abstract class Computer
    {
        // Private properties
        private string brand;
        private int ram;
        private string os;
        private Processor cpu; // Composing

        // public properties
        public string Brand
        {
            get { return brand; }
            set { brand = value;  }
        }

        public int RAM
        {
            get { return ram; }
            set { ram = value; }
        }

        public string OS
        {
            get { return OS; }
            set { os = value; }
        }

        public Processor CPU
        {
            get { return cpu; }
            set { cpu = value; }
        }

        public virtual void DisplaySpec() //method can be overwritten in a chald class
        {
            Console.WriteLine($"Brand: {brand}\nCPU: {cpu.Name} {cpu.TotalCores()}\nRAM: {ram} GB\nOS: {os}");
        }
    }
}
