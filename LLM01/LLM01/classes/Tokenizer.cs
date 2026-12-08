using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.Serialization.Formatters;
using System.Text.RegularExpressions;

namespace LLM01.classes
{
    public class Tokenizer
    {
        /// <summary>
        /// Corpus : The entire content given to the tokenizer to be able to fuse tokens.
        /// The larger the corpus, the more accurate the fusions.
        /// Loaded from a .txt file
        /// </summary>
        private List<string> Corpus { get; set; }
        /// <summary>
        /// Frequences: The token to merge with the amount of times it has been found in the Corpus.
        /// For example if the corpus is "abc", then the Frequences are :
        /// a + b = 1
        /// b + c = 1
        /// ab + c = 1
        /// a + bc = 1
        /// </summary>
        private SortedDictionary<(string, string), uint> Frequences { get; set; }
        /// <summary>
        /// Vocabulary: A simple list of token + id.
        /// Each token has it's unique id.
        /// An id is a positive entire number.
        /// </summary>
        private SortedDictionary<uint, string> Vocabulary { get; set; }
        /// <summary>
        /// Fusions: This is the history of all fusions that happened on the given text when tokenizing.
        /// </summary>
        public List<(string, string)> Fusions { get; private set; }

        /// <summary>
        /// Constructor: Create a new instance of the class 'Tokenizer' based on the file containing the corpus.
        /// The filepath must lead to an existing .txt file
        /// </summary>
        /// <param name="path"></param>
        /// <exception cref="ArgumentException"></exception>
        public Tokenizer(string path)
        {
            // Nonexistent file or wrong file type
            if (!File.Exists(path) || !path.EndsWith(".txt")) throw new ArgumentException("The given filepath doesn't meet the required conditions. It must be: existing, .txt");

            // New object creation
            Corpus = File.ReadAllText(path).Split(['.', '?', '!', ';']).ToList();
            Frequences = CountAllFrequences(Corpus);
        }

        private SortedDictionary<(string, string), uint> CountAllFrequences(List<string> input)
        {
            input.ForEach(sentence =>
            {
                CountFrequences(sentence);

            });

            throw new NotImplementedException();
        }
        private SortedDictionary<(string, string), uint> CountFrequences(string input)
        {
            // Vars
            SortedDictionary<(string, string), uint> result = new();
            List<char> chars = input.Split().ToList().Select(c => char.Parse(c)).ToList();

            // Process
            // Count every pair of chars (i, i + 1)
            for (int i = 0; i < chars.Count - 1; i++)
            {
                if (result.ContainsKey((chars[i].ToString(), chars[i + 1].ToString())))
                    result[(chars[i].ToString(), chars[i + 1].ToString())] += 1;
                else
                    result.Add((chars[i].ToString(), chars[i + 1].ToString()), 1);
            }

            // Return
            return result;
        }
    }
}
