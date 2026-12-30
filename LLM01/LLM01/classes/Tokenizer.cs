using Spectre.Console;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Mail;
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
                if (!Vocabulary.ContainsValue(c.ToString())) Vocabulary.Add((uint)Vocabulary.Count, c.ToString());
            });

            // +-----------
            // | Computing
            // +-----------
            // Perform the count-merge-add process until the vocabulary is full
            bool validMerge = true;
            while(Vocabulary.Count < vocabularySize && validMerge)
            {
                var (prefix, suffix) = GetMostFrequentPair(this.Corpus);
                int mergeCount = MergePair(prefix, suffix);

                // If the count is 0, no pair was merged - stop trying to merge and signal it. Then continue normally.
                if (mergeCount <= 0)
                {
                    AnsiConsole.MarkupLine($"[blue]! INFO: [italic]No pair was merged, are you sure the vocabulary size ({vocabularySize}) is adapted to the initial corpus size ({fileContent.ToCharArray().ToList().Count}) ?[/][/]");
                    validMerge = false;
                    return;
                }
                bool registered = RegisterMergeRule(prefix, suffix);

                // If registered is false, it means something went wrong while registering new merge rule
                if (!registered)
                {
                    AnsiConsole.MarkupLine($"[yellow]!! WARNING: [italic]The tokenizer encountered an error while registering new pair. Either not pair was given or the pair was already merged.[/][/]");
                    validMerge = false;
                    return;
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
            if (scoreBoard.Count == 0) throw new Exception("Not able to merge any tokens, scoreboard is empty");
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
            // +------
            // | Vars
            // +------
            int mergeCount = 0;

            // +-----------
            // | Computing
            // +-----------
            // Merge every instance of "a" + "b" into "ab", where "a" is the prefix and "b" is the suffix
            Corpus.ForEach(sentence =>
            {
                for (int i = 0; i < sentence.Count - 1; i++)
                {
                    if (sentence[i] == prefix && sentence[i + 1] == suffix)
                    {
                        sentence[i] = prefix + suffix;
                        sentence.RemoveAt(i + 1);
                        mergeCount++;
                    }
                }
            });

            // +--------
            // | Return
            // +--------
            return mergeCount;
        }
        /// <summary>
        /// Adds the new token, made by adding prefix and suffix, to the merge history and the vocabulary.
        /// </summary>
        /// <param name="prefix">First part of the new token.</param>
        /// <param name="suffix">Second part of the new token.</param>
        /// <returns>True if the operation was successful, false if something went wrong.</returns>
        private bool RegisterMergeRule(string prefix, string suffix)
        {
            // Add prefix and suffix to fusion history
            FusionHistory.Add((prefix, suffix));
            // Add prfix + suffix to vocabulary
            // And also return true if 1. vocabulary has been updated && FusionHistory contains exactly one record for prefix, suffix
            return Vocabulary.TryAdd<uint, string>((uint)Vocabulary.Count, prefix + suffix) && FusionHistory.Where(row => row == (prefix, suffix)).Count() == 1;
        }
    }
}
