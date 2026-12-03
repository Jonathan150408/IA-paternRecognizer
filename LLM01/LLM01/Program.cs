using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LLM01.classes;

namespace LLM01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tokenizer Tokenizer = new();
            Console.Write("Full filepath please :");
            Console.Write(Tokenizer.LoadCorpus(Console.ReadLine()!));
            Console.ReadKey(true);
        }
    }
}
