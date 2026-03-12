using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Give me the Last number to find 1 to n even :");
            int n = int.Parse(Console.ReadLine());
            for(int i = 0; i <= n; i++)
            {
                if (i % 2 == 0)
                {
                    Console.Write("\n"+i);
                }
            }
        }
    }
}
