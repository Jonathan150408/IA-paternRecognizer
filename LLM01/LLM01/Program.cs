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
            Tokenizer tokenizer = new("C:\\Users\\jnats\\OneDrive\\Documents\\GitHub\\IA-paternRecognizer\\LLM01\\corpus.txt");
            tokenizer.DebugShowFrequences();

            Console.ReadKey(true);
        }
    }
}
