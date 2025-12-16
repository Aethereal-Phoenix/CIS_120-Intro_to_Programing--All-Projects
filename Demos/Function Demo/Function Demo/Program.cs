using System.ComponentModel;

namespace Function_Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to thing reverser. What kind of thing do you want to reverse?");
            string userTopic = Console.ReadLine();
            Console.WriteLine($"Thank you. How many {userTopic}s do you want to reverse?");
            int topicCount = int.Parse(Console.ReadLine());

            string[] topics = new string[topicCount];

            // Iterate through topic array to load data
            for (int i = 0; i < topicCount; i++)
            {
                // Set udser value to user input from collectString function
                topics[i] = CollectString(userTopic);
            }

            // Iterate through the topics to display the data
            for (int i = 0; i < topicCount; i++)
            {
                // Display the original and reverse value using DisplayString function
                DisplayString(topics[i]);
            }
        }

        // Function to collect string from the user
        public static string CollectString(string topic)
        {
            Console.WriteLine($"Please enter the name of your {topic}:")
            string str = Console.ReadLine();
            return str;

        }

        // Function to display a string and its reverse
        public static void DisplayString(string str)
        {
            Console.WriteLine($"{str} reversed is:\t{ReverseString(str)}");
        }

        // Function to reverse a string
        public static string ReverseString(string str)
        {
            // Setup variable to return with default value
            string revString = "";

            // Iterate through the string backwards to update revString

            for(int i = (str.Length - 1); i >= 0; i--)
            {
                revString += str[i];
            }

            // Return the reverse string
            return revString;
        }
    }
}
