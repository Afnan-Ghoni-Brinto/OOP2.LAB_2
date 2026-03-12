using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_2._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int fact = 1;
            Console.Write("Give us The VALUE:");
            int a=int.Parse(Console.ReadLine());
            for(int i = 1; i <= a; i++)
            {
                fact = fact * i;
            }
            Console.WriteLine("Factorial of " + a + " is: " + fact);
        }
    }
}
