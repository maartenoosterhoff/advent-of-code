using AdventOfCode2022.Utils;
using FluentAssertions;

namespace AdventOfCode2022.Puzzle6;

public class Runner
{
    [Test]
    [Arguments("mjqjpqmgbljsphdztnvjfqwrcgsmlb", false, 7)]
    [Arguments("bvwbjplbgvbhsrlpgdmjqwftvncz", false, 5)]
    [Arguments("nppdvjthqldpwncqszvftbrmjlhg", false, 6)]
    [Arguments("nznrnfrfntjfmvfwmzdfjlvtqnbhcprsg", false, 10)]
    [Arguments("zcfzfwzzqfrljwzlrfnpqdbhtmscgvjw", false, 11)]
    [Arguments("Input", true, 1766)]
    public void RunAlpha(string input, bool isEmbeddedResource, int expected)
    {
        var actual = Execute(input, isEmbeddedResource, 4);
        actual.Should().Be(expected);
    }

    [Test]
    [Arguments("mjqjpqmgbljsphdztnvjfqwrcgsmlb", false, 19)]
    [Arguments("bvwbjplbgvbhsrlpgdmjqwftvncz", false, 23)]
    [Arguments("nppdvjthqldpwncqszvftbrmjlhg", false, 23)]
    [Arguments("nznrnfrfntjfmvfwmzdfjlvtqnbhcprsg", false, 29)]
    [Arguments("zcfzfwzzqfrljwzlrfnpqdbhtmscgvjw", false, 26)]
    [Arguments("Input", true, 2383)]
    public void RunBeta(string input, bool isEmbeddedResource, int expected)
    {
        var actual = Execute(input, isEmbeddedResource, 14);
        actual.Should().Be(expected);
    }

    private static int Execute(string input, bool isEmbeddedResource, int uniqueLength)
    {
        if (isEmbeddedResource)
        {
            input = EmbeddedResourceReader.Read<Runner>(input).Single();
        }

        var index = 0;

        while (true)
        {
            var chars = input.Skip(index).Take(uniqueLength).ToArray();
            var charsAreUnique = chars.GroupBy(x => x).All(x => x.Count() == 1);

            if (charsAreUnique)
            {
                return index + uniqueLength;
            }

            index++;
        }
    }
}