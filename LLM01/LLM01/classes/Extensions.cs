using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LLM01.classes
{
    public static class Extensions
    {
        /// <summary>
        /// Normalize the string and prepare it to be tokenized. 
        /// 1. Lower the string
        /// 2. Get rid of every accent
        /// </summary>
        /// <param name="input"></param>
        /// <returns>A string ready to be tokenized</returns>
        public static string ToNormalized(this string input)
        {
            string output = input.ToLower();
            new List<(string rule, string norm)>() {
                (@"[àáâäãå]", "a"),
                (@"[æ]", "ae"),
                (@"[ç]", "c"),
                (@"[éèêë]", "e"),
                (@"[ìíîï]", "i"),
                (@"[ñ]", "n"),
                (@"[òóôöõ]", "o"),
                (@"[œ]", "oe"),
                (@"[ùúûü]", "u"),
                (@"[ýÿ]", "y"),
                (@"[’‘]", "'"),
                (@"[“”«»]", "\""),
                (@"[–—]", "-"),
                (@"[…]", "...")
            }.ForEach(pair => output = Regex.Replace(output, pair.rule, pair.norm));

            return output;
        }
        /// <summary>
        /// Concatenates a chunk of strings from the specified list range.
        /// </summary>
        /// <remarks>The returned chunk ends at the exclusive position calculated by adding <paramref
        /// name="fromIndex"/> and <paramref name="toIndex"/>.</remarks>
        /// <param name="input">The list of strings to process.</param>
        /// <param name="fromIndex">The zero-based starting index of the chunk.</param>
        /// <param name="toIndex">The number of elements to include in the chunk.</param>
        /// <returns>The concatenated strings in the selected chunk.</returns>
        public static string TakeListChunk(this List<string> input, int fromIndex, int toIndex) => string.Concat(input.Take(fromIndex + toIndex).Skip(fromIndex).ToList());
    }
}
