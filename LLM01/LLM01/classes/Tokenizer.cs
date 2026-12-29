using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.Serialization.Formatters;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml.XPath;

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
        private SortedList<(string, string), uint> Frequences { get; set; }
        /// <summary>
        /// Vocabulary: A simple list of token + id.
        /// Each token has it's unique id.
        /// An id is a positive entire number.
        /// </summary>
        private SortedList<uint, string> Vocabulary { get; set; }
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
        public Tokenizer(string path, int vocabularySize = 8000)
        {
            // ┌-------¬
            // | Check |
            // └-------┘
            // Nonexistent file or wrong file type
            if (!File.Exists(path) || !path.EndsWith(".txt")) throw new ArgumentException("The given filepath doesn't meet the required conditions. It must be: existing, .txt");

            // ┌------¬
            // | Init |
            // └------┘
            Corpus = [];
            Frequences = [];
            Vocabulary = [];
            Fusions = [];

            // ┌-------------------¬
            // | Values assignment |
            // └-------------------┘
            var fileContent = File.ReadAllText(path);
            // Split sentences and add them in Corpus
            Corpus = fileContent.Split(['.', '?', '!', ';']).ToList();
            // Add every letter to the vocabulary
            // Review: Id is currently equals to the char casted as uint, see with id generations for tokens in vocabulary
            fileContent.ToCharArray().ToList().ForEach(c =>
            {
                if (!Vocabulary.ContainsValue(c.ToString())) Vocabulary.Add((uint)c, c.ToString());
            });
            // Compute fusions and vocabulary
            for (int i = 0; i < vocabularySize - 100; i++) // Review: replace 100 by the initial vocabulary size
            {
                var (key, value) = CountFrequences();
                MergePair(key.firstPart, key.secondPart);
            }
        }

        /// <summary>
        /// Counts word pairs across the input sentences and returns the most frequent pair.
        /// </summary>
        /// <remarks>When multiple pairs have the highest frequency, the pair with the smallest key is selected.</remarks>
        /// <returns>The most frequent word-pair tuple and its frequency.</returns>
        private ((string firstPart, string secondPart) key, uint value) CountFrequences()
        {
            // Vars
            SortedList<(string, string), uint> result = new();

            // Process
            this.Corpus.ForEach(sentence =>
            {
                // Counts every pairs in the sentence and add it to the result
                CountSentenceFrequences(sentence).ToList().ForEach(pair =>
                {
                    if (result.ContainsKey(pair.Key))
                    {
                        result[pair.Key] += pair.Value;
                    }
                    else
                    {
                        result.Add(pair.Key, pair.Value);
                    }
                });
            });

            // Get most found merge and return it
            uint biggestValue = result.Max(pair => pair.Value);
            var mostfound = result.Where(pair => pair.Value == biggestValue).OrderBy(pair => pair.Key).First();
            return (mostfound.Key, mostfound.Value);
        }
        /// <summary>
        /// Counts the occurrences of each adjacent pair of characters in a string.
        /// </summary>
        /// <param name="input">The text to analyze.</param>
        /// <returns>A sorted list containing each adjacent character pair and its frequency.</returns>
        private SortedList<(string, string), uint> CountSentenceFrequences(string input)
        {
            // Vars
            SortedList<(string, string), uint> result = new();
            List<char> chars = input.ToCharArray().ToList();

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
        private int MergePair(string firstPart, string secondPart)
        {
            // Vars
            int mergeCount = 0;

            // Process
            // Merge each occurence of the pair in the Corpus
            for (int i = 0; i < Corpus.Count - 1; i++)
            {
                if (Corpus[i] == firstPart && Corpus[i + 1] == secondPart)
                {
                    Corpus[i] = firstPart + secondPart;
                    Corpus.RemoveAt(i + 1);
                    mergeCount++;
                }
            }

            // Return
            return mergeCount;
        }
    }
}
