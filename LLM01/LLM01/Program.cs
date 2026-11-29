using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LLM01.Classes;

namespace LLM01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write(Console.ReadLine()!.ToNormalized());
            Console.ReadKey(true);
        }
    }
}
