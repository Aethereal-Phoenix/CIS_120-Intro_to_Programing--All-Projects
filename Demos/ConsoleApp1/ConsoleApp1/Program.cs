namespace Functions_Demo_II
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        private static int Sum(int x, int y)
        {
            return x + y;
        }

        private static double Sum(double x, double y)
        {
            return x + y;
        }
        private static double Sum(double x, int y)
        {
            return x + y;
        }

        private static double Sum(int x, double y)
        {
            return x + y;
        }
    }
}
