namespace Selection_structures_demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter total number of points for assignment here:");
            double totalPoints= double.Parse(Console.ReadLine());

            Console.WriteLine("What was your score:");
            double score = double.Parse(Console.ReadLine());

            if (score < 0 || score > totalPoints)
            {
                Console.WriteLine("Invalid score entered! Press enter to try again.");
                Console.ReadLine(); //give user chance to read and acknowledge before closing
                return; //terminate the program
            }

            Console.WriteLine("How many days late did you turn this in?");
            int daysLate = int.Parse(Console.ReadLine());

            //calculate grade after applying late penalty
            double grade = score / totalPoints;

            switch (daysLate)
            {
                case 0:
                    break;
                case 1:
                    grade = grade * .9;
                    break;
                case 2:
                    grade = grade * .75;
                    break;
                case 3:
                    grade = grade * .5;
                    break;
                default:
                    grade = 0;
                    break;
            }
            //determine the letter grade
            string letter = "X";
            grade = grade * 100;

            if (grade > 89)
            {
                letter = "A";
            }
            else if (grade > 79)
            {
                letter = "B";
            }
            else if (grade > 69)
            {
                letter = "C";
            }
            else if (grade > 59)
            {
                letter = "D";
            }
            else
            {
                letter = "F";
            }
            //output feedback to you.
            Console.WriteLine($"You earned {score} out of {totalPoints} your final grade was an {grade}% ({letter}) you turned in your assignment {daysLate} days late.");
        }
    }
}
