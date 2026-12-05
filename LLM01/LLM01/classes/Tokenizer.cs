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
        public Tokenizer(string path, int fusionResearchDepth = 8)
        {
            // Nonexistent file or wrong file type
            if (!File.Exists(path) || !path.EndsWith(".txt")) throw new ArgumentException("The given filepath doesn't meet the required conditions. It must be: existing, .txt");

            // New object creation
            Corpus = File.ReadAllText(path).ToCharArray().ToList().Select(c => c.ToString()).ToList();
            Frequences = new();
            Fusions = new();
            // Frequence computing
            CountFrequences(fusionResearchDepth);
        }

        private void CountFrequences(int depth)
        {
            for (int i = 0; i < depth; i++)
            {
                // Browse the corpus and add every pair
                for (int index = 0; index < Corpus.Count - 1; index++)
                {
                    (string, string) pair = (Corpus[index], Corpus[index + 1]);
                    if (Frequences.ContainsKey(pair))
                    {
                        Frequences[pair] += 1;
                    }
                    else
                    {
                        Frequences.Add(pair, 1);
                    }
                }
                // Find most common pair
                KeyValuePair<(string, string), uint> mostCommonPair = Frequences.OrderByDescending(p => p.Value).ElementAt(0);

                // DEBUG
                Console.WriteLine($"Depth = {i}, Most common pair = {mostCommonPair.Key.Item1} + {mostCommonPair.Key.Item2}");

                // Merge every instance of that pair in the corpus
                for (int j = 0; j < Corpus.Count - 1; j++)
                {
                    if (Corpus[j] == mostCommonPair.Key.Item1 && Corpus[j + 1] == mostCommonPair.Key.Item2)
                    {
                        Corpus[j] += Corpus[j + 1];
                        Corpus.RemoveAt(j + 1);
                    }
                }

                // Reset frequences
                Frequences.Clear();

                // Add merge to history
                Fusions.Add((mostCommonPair.Key.Item1, mostCommonPair.Key.Item2));
            }
        }
        public void DebugShowFrequences()
        {
            var selected = Frequences.Where(f => f.Value > 0);
            selected.ToList().ForEach(f =>
            {
                Console.WriteLine($"{f.Key.Item1} + {f.Key.Item2} possède {f.Value} occurences");
            });
        }
    }
}
