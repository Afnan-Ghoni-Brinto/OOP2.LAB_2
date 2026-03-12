using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_2._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int odd=0;
            int even=0;
            for(int i=1; i<=100; i++)
            {
                if (i % 2 == 0)
                {
                    even = even + i;
                }
                else
                {
                    odd = odd + i; 
                }
            }
            Console.WriteLine("Total of even:"+even);
            Console.WriteLine("Total of odd:" + odd);
        }
    }
}
