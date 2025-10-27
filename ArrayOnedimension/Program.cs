using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayOnedimension
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //                        0   1   2   3   4  
            int[] arr = new int[5] { 10, 20, 30, 40, 50 };
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Element at index " + i + ":" + arr[i]);
            }
            Console.WriteLine();
        }
    }
}
