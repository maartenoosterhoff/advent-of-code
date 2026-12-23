using AdventOfCode2021.Utils;
using FluentAssertions;

namespace AdventOfCode2021.Puzzle1;

public class Runner
{
    [Test]
    [Arguments("TestInput", 7)]
    [Arguments("Input", 1527)]
    public void RunAlpha(string filename, int expected)
    {
        var count = 0;
        var lines = EmbeddedResourceReader.Read<Runner>(filename);
        if (lines.Length > 1)
        {
            var current = -1;
            foreach (var line in lines)
            {
                if (current == -1)
                {
                    current = int.Parse(line);
                }
                else
                {
                    var prev = current;
                    current = int.Parse(line);
                    if (current > prev)
                    {
                        count++;
                    }
                }
            }
        }
        var actual = count;

        actual.Should().Be(expected);
    }

    [Test]
    [Arguments("TestInput", 5)]
    [Arguments("Input", 1575)]
    public void RunBeta(string filename, int expected)
    {
        var count = 0;
        var data = EmbeddedResourceReader.Read<Runner>(filename).Select(int.Parse).ToArray();
        if (data.Length > 3)
        {
            var last4Values = data.Take(3).ToList();

            bool IsCurrentWindowLargerThanPrevWindow(IReadOnlyList<int> items)
            {
                if (items.Count != 4)
                {
                    throw new InvalidOperationException();
                }

                return items[0] + items[1] + items[2] < items[1] + items[2] + items[3];
            }

            foreach (var item in data)
            {
                last4Values.Add(item);
                if (last4Values.Count > 4)
                {
                    last4Values.RemoveAt(0);
                }
                if (IsCurrentWindowLargerThanPrevWindow(last4Values))
                {
                    count++;
                }
            }
        }

        var actual = count;

        actual.Should().Be(expected);
    }
}