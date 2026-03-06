using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathComparisonOperatorAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Anonymous Income Comparison Program");
            Console.ReadLine();
            Console.WriteLine("Person 1: Please enter your hourly rate");
            int hourlyRate1 = Convert.ToInt32(Console.ReadLine());
            Console.ReadLine();
            Console.WriteLine("Person 1: Please enter your hours worked per week");
            int hoursWorked1 = Convert.ToInt32(Console.ReadLine());
            Console.ReadLine();
            Console.WriteLine("Person 2: Please enter your hourly rate");
            int hourlyRate2 = Convert.ToInt32(Console.ReadLine());
            Console.ReadLine();
            Console.WriteLine("Person 2: Please enter your hours worked per week");
            int hoursWorked2 = Convert.ToInt32(Console.ReadLine());
            Console.ReadLine();
            Console.WriteLine("Annual salary of Person 1: " + hourlyRate1 * hoursWorked1 * 52);
            Console.ReadLine();
            Console.WriteLine("Annual salary of Person 2: " + hourlyRate2 * hoursWorked2 * 52);
            Console.ReadLine();
            Console.WriteLine("Does Person 1 make more money than Person 2?");
            Console.ReadLine();
            bool makesMore = hourlyRate1 * hoursWorked1 * 52 >= hourlyRate2 * hoursWorked2 * 52;
            Console.WriteLine(makesMore);
            Console.ReadLine();
        }
    }
}
