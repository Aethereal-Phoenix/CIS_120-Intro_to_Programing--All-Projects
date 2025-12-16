namespace _03__Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Get numbers from user and set variables
            Console.WriteLine("Enter first number here:");
            double firstNum = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter second number here:");
            double secondNum = double.Parse(Console.ReadLine());

            //Display results
            Console.WriteLine("Addition:" + (firstNum + secondNum));
            Console.WriteLine("Subtraction:" + (firstNum - secondNum));
            Console.WriteLine("Multiplication:" + (firstNum * secondNum));
            Console.WriteLine("Division:" + (firstNum / secondNum));
            Console.WriteLine("Modulus:" + (firstNum % secondNum));
        }
    }
}
