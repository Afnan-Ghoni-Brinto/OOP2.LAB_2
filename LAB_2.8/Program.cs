using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_2._8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float physics, chemistry, biology, mathematics, computer;
            float total, percentage;

            Console.Write("Enter Physics marks: ");
            physics = Convert.ToSingle(Console.ReadLine());

            Console.Write("Enter Chemistry marks: ");
            chemistry = Convert.ToSingle(Console.ReadLine());

            Console.Write("Enter Biology marks: ");
            biology = Convert.ToSingle(Console.ReadLine());

            Console.Write("Enter Mathematics marks: ");
            mathematics = Convert.ToSingle(Console.ReadLine());

            Console.Write("Enter Computer marks: ");
            computer = Convert.ToSingle(Console.ReadLine());

            total = physics + chemistry + biology + mathematics + computer;
            percentage = total / 5;

            Console.WriteLine("Percentage: " + percentage);

            if (percentage >= 90)
                Console.WriteLine("Grade: A+");
            else if (percentage >= 85)
                Console.WriteLine("Grade: A");
            else if (percentage >= 80)
                Console.WriteLine("Grade: B+");
            else if (percentage >= 75)
                Console.WriteLine("Grade: B");
            else if (percentage >= 50)
                Console.WriteLine("Grade: C+");
            else
                Console.WriteLine("Grade: F");
        }
    }

}
