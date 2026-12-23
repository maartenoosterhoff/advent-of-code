using AdventOfCode2026.Utils;
using FluentAssertions;

namespace AdventOfCode2026.Puzzle1;

public class Runner
{
    [Test]
    [Arguments("TestInput", 186276)]
    [Arguments("Input", 114404778)]
    public void RunAlpha(string filename, int expected)
    {
        var lines = EmbeddedResourceReader.Read<Runner>(filename);
        var nrs = lines.Select(int.Parse);
        var top3 = nrs
            .GroupBy(x => x)
            .Select(x => new { Number = x.Key, Count = x.Count() })
            .OrderByDescending(x => x.Count)
            .Take(3)
            .Select(x => x.Number)
            .ToArray();
        var actual = top3[0] * top3[1] * top3[2];

        actual.Should().Be(expected);
    }

    [Test]
    [Arguments("TestInput", 193050)]
    [Arguments("Input", 301848182)]
    public void RunBeta(string filename, int expected)
    {
        var lines = EmbeddedResourceReader.Read<Runner>(filename);
        var nrs = lines.Select(int.Parse);
        var top3 = nrs
            .GroupBy(x => x)
            .Select(x => new { Number = x.Key, Count = x.Count() })
            .OrderBy(x => x.Count)
            .Take(3)
            .Select(x => x.Number)
            .ToArray();
        var actual = top3[0] * top3[1] * top3[2];

        actual.Should().Be(expected);
    }
}