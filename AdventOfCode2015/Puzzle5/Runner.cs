using AdventOfCode2015.Utils;
using FluentAssertions;

namespace AdventOfCode2015.Puzzle5;

public class Runner
{
    [Test]
    [Arguments("TestInput", 2)]
    [Arguments("Input", 258)]
    public void RunAlpha(string filename, int expected)
    {
        var actual = Execute(
            filename,
            item =>
                item.Count(x => _vowels.Contains(x)) >= 3 &&
                _doubles.Any(item.Contains) &&
                !_illegals.Any(item.Contains));

        actual.Should().Be(expected);
    }

    private readonly char[] _vowels = ['a', 'e', 'i', 'o', 'u'];
    private readonly string[] _doubles = Enumerable.Range(0, 26).Select(x => new string((char)('a' + x), 2)).ToArray();
    private readonly string[] _illegals = ["ab", "cd", "pq", "xy"];

    private readonly string[] _anyLetterCombis =
        (from x in Enumerable.Range(0, 26)
         from y in Enumerable.Range(0, 26)
         select $"{(char)('a' + x)}{(char)('a' + y)}"
        ).ToArray();

    [Test]
    [Arguments("TestInput2", 2)]
    [Arguments("Input", 53)]
    public void RunBeta(string filename, int expected)
    {
        var actual = Execute(
            filename,
            item =>
            {
                var containsAnyPair = _anyLetterCombis.Any(x => ContainsPair(item, x));
                var containsRepeatLetter = ContainsRepeatLetter(item);

                return containsAnyPair && containsRepeatLetter;
            });
        actual.Should().Be(expected);
    }

    private static bool ContainsPair(string item, string pair)
    {
        var pos1 = item.IndexOf(pair);
        if (pos1 < 0)
        {
            return false;
        }

        var pos2 = item.IndexOf(pair, pos1 + pair.Length);
        if (pos2 < 0)
        {
            return false;
        }

        return (pos2 - pos1) >= 2;
    }

    private static bool ContainsRepeatLetter(string item)
    {
        for (var i = 0; i < item.Length - 2; i++)
        {
            if (item[i] == item[i + 2])
            {
                return true;
            }
        }

        return false;
    }

    private static int Execute(string filename, Func<string, bool> finder)
    {
        var lines = EmbeddedResourceReader.Read<Runner>(filename);

        return lines.Where(line => !string.IsNullOrEmpty(line)).Count(finder);
    }
}