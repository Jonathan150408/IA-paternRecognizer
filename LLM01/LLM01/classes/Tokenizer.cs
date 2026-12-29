using Spectre.Console;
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
        /// The Corpus separates the sentences so no cross-sentence fusion can append.
        /// <remarks>
        /// The larger the corpus, the more accurate the fusions.
        /// Loaded from a .txt file
        /// </remarks>
        /// </summary>
        private List<List<string>> Corpus { get; set; }
        /// <summary>
        /// Vocabulary: A simple list of token + id.
        /// Each token has it's unique id.
        /// An id is a positive entire number.
        /// </summary>
        private SortedList<uint, string> Vocabulary { get; set; }
        /// <summary>
        /// Fusions: This is the history of all fusions that happened on the given text when tokenizing.
        /// It contains all the fusions made on the corpus in the order. Keeping the order is vital, never shuffle the values.
        /// </summary>
        private List<(string, string)> FusionHistory { get; set; }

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
            var fileContent = File.ReadAllText(path);
            Corpus = fileContent.Split(['.', '?', '!', ';']).ToList().Select(sentence => sentence.ToCharArray().Select(character => character.ToString()).ToList()).ToList();
            // Add every letter to the vocabulary
            // Review: Id is currently equals to the char casted as uint, see with id generations for tokens in vocabulary
            fileContent.ToCharArray().ToList().ForEach(c =>
            {
                if (!Vocabulary.ContainsValue(c.ToString())) Vocabulary.Add((uint)c, c.ToString());
            });

            // +-----------
            // | Computing
            // +-----------
            // Perform the count-merge-add process until the vocabulary is full
            while(Vocabulary.Count < vocabularySize)
            {
                var (prefix, suffix) = GetMostFrequentPair(this.Corpus);
                int mergeCount = MergePair(prefix, suffix);
                RegisterMergeRule(prefix, suffix);

                // If the count is 0, no pair was merged - stop trying to merge and signal it. Then continue normally.
                if (mergeCount <= 0)
                {
                    AnsiConsole.MarkupLine($"[blue]! INFO: [italic]No pair was merged, are you sure the vocabulary size ({vocabularySize}) is adapted to the initial corpus size ({fileContent.ToCharArray().ToList().Count}) ?[/][/]");
                    // To resume coding, here, add an early exit if no new pair was merged
                }
            }
        }

        /// <summary>
        /// Get the most recurrent pair of tokens from the input.
        /// </summary>
        /// <remarks>
        /// Input must be updated and have it's token merged else, the same pair will always show.
        /// </remarks>
        /// <param name="input">All the tokens to analyse and then count.</param>
        /// <returns>A single pair of tokens called prefix and suffix.</returns>
        private static (string prefix, string suffix) GetMostFrequentPair(List<List<string>> input)
        {
            // +------
            // | Vars
            // +------
            SortedList<(string prefix, string suffix), uint> scoreBoard = [];

            // +-------
            // | Count
            // +-------
            input.ForEach(sentence =>
            {
                // For every char in the sentence
                for (int i = 0; i < sentence.Count - 1; i++)
                {
                    if (scoreBoard.ContainsKey((sentence[i], sentence[i + 1])))
                    {
                        scoreBoard[(sentence[i], sentence[i + 1])] += 1;
                    }
                    else
                    {
                        scoreBoard.Add((sentence[i], sentence[i + 1]), 1);
                    }
                }
            });

            // +--------
            // | Result
            // +--------
            // 1. Where to get the row with max value
            // 3. OrderBy to order the results (if more than one) alphabeticaly
            // 4. First to only get the first row
            // 5. .Key to only return the key
            uint maxValue = scoreBoard.MaxBy(row => row.Value).Value;
            return scoreBoard.Where(row => row.Value == maxValue)
                .OrderBy(row => row.Key)
                .First()
                .Key;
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
        /// Adds the new token, made by adding prefix and suffix, to the merge history and the vocabulary.
        /// </summary>
        /// <param name="prefix">First part of the new token.</param>
        /// <param name="suffix">Second part of the new token.</param>
        private void RegisterMergeRule(string prefix, string suffix)
        {
            throw new NotImplementedException();
        }
    }
}
