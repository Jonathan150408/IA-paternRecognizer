using System.Reflection;
using LLM01.classes;
using Xunit;

namespace LLM01.Tests;

public class TokenizerTests
{
    private static readonly MethodInfo GetMostFrequentPairMethod =
        typeof(Tokenizer).GetMethod("GetMostFrequentPair", BindingFlags.NonPublic | BindingFlags.Static)
        ?? throw new InvalidOperationException("GetMostFrequentPair method was not found.");

    [Fact]
    public void GetMostFrequentPair_ReturnsPairWithHighestFrequencyAcrossSequences()
    {
        List<List<string>> input =
        [
            ["a", "b", "a", "b"],
            ["a", "b"]
        ];

        Assert.Equal(("a", "b"), InvokeGetMostFrequentPair(input));
    }

    [Fact]
    public void GetMostFrequentPair_CountsOverlappingPairs()
    {
        List<List<string>> input = [["a", "a", "a"]];

        Assert.Equal(("a", "a"), InvokeGetMostFrequentPair(input));
    }

    [Fact]
    public void GetMostFrequentPair_DoesNotCountAcrossSequenceBoundaries()
    {
        List<List<string>> input =
        [
            ["a"],
            ["b", "a"]
        ];

        Assert.Equal(("b", "a"), InvokeGetMostFrequentPair(input));
    }

    [Fact]
    public void GetMostFrequentPair_UsesAlphabeticalOrderToBreakTies()
    {
        List<List<string>> input = [["b", "c", "a", "b"]];

        Assert.Equal(("a", "b"), InvokeGetMostFrequentPair(input));
    }

    private static (string prefix, string suffix) InvokeGetMostFrequentPair(List<List<string>> input)
    {
        return ((string prefix, string suffix))GetMostFrequentPairMethod.Invoke(null, [input])!;
    }
}
