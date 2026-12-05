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
        /// Takes a list of strings and concat them into one single string.
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static string ConcatList(this List<string> list, string delimiter="") => string.Join(delimiter, list);
        public static List<string> TakeListChunk(this List<string>)
    }
}
