using System;
using System.Collections.Generic;
using System.IO;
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
            Tokenizer tokenizer = new(Path.Combine(Directory.GetCurrentDirectory(), "data/corpus.txt"), 30);
            Console.ReadKey(true);
        }
    }
}
