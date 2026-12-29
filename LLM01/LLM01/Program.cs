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
        private const int VOCABULARY_SIZE = 8000;
        static void Main(string[] args)
        {
            Tokenizer tokenizer = new(Path.Combine(Directory.GetCurrentDirectory(), "data/corpus.txt"), VOCABULARY_SIZE);
            Console.ReadKey(true);
        }
    }
}
