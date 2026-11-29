using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace LLM01.Classes
{
    public static class Tokenizer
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
        public static List<string> Tokenize(this string input) { return []; }
    }
}
