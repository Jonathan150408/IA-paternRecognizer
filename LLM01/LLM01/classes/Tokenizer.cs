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
        private List<char> Corpus { get; set; }
        /// <summary>
        /// Vocabulary: A simple list of token + id.
        /// Each token has it's unique id.
        /// An id is a positive entire number.
        /// </summary>
        private SortedList<uint, string> Vocabulary { get; set; }
        /// <summary>
        /// Fusions: This is the history of all fusions that happened on the given text when tokenizing.
        /// </summary>
        public List<(string, string)> FusionHistory { get; private set; }

        /// <summary>
        /// Constructor: Create a new instance of the class 'Tokenizer' based on the file containing the corpus.
        /// The filepath must lead to an existing .txt file
        /// </summary>
        /// <param name="path"></param>
        /// <exception cref="ArgumentException"></exception>
        public Tokenizer(string path, int vocabularySize = 8000)
        {
            // +-------
            // | Check
            // +-------
            // Nonexistent file or wrong file type
            if (!File.Exists(path) || !path.EndsWith(".txt")) throw new ArgumentException("The given filepath doesn't meet the required conditions. It must be: existing, .txt");

            // +------
            // | Init
            // +------
            Corpus = [];
            Vocabulary = [];
            FusionHistory = [];

            // +-------------------
            // | Values assignment
            // +-------------------
            var fileContent = File.ReadAllText(path).ToCharArray().ToList();
            Corpus = fileContent;
            // Add every letter to the vocabulary
            // Review: Id is currently equals to the char casted as uint, see with id generations for tokens in vocabulary
            fileContent.ForEach(c =>
            {
                if (!Vocabulary.ContainsValue(c.ToString())) Vocabulary.Add((uint)c, c.ToString());
            });
        }

        /// <summary>
        /// Get the most recurrent pair of tokens from the input.
        /// </summary>
        /// <remarks>
        /// Input must be updated and have it's token merged else, the same pair will always show.
        /// </remarks>
        /// <param name="input">All the tokens to analyse and then count.</param>
        /// <returns>A single pair of tokens called prefix and suffix.</returns>
        private (string prefix, string suffix) GetMostFrequentPair(List<char> input)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Merge the most reccurent pair of tokens.
        /// </summary>
        /// <param name="prefix">First part of the new token.</param>
        /// <param name="suffix">Second part of the new token.</param>
        /// <returns>The number of fusion applied.</returns>
        private int MergePair(string prefix, string suffix)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Adds the new token, made by adding prefix and suffix, to the merge history.
        /// </summary>
        /// <param name="prefix">First part of the new token.</param>
        /// <param name="suffix">Second part of the new token.</param>
        private void AddToMergeHistory(string prefix, string suffix)
        {
            throw new NotImplementedException();
        }
    }
}
