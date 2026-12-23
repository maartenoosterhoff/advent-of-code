using AdventOfCode2021.Utils;
using FluentAssertions;

namespace AdventOfCode2021.Puzzle2;

public class Runner
{
    [Test]
    [Arguments("TestInput", 150)]
    [Arguments("Input", 1499229)]
    public void RunAlpha(string filename, int expected)
    {
        var position = 0;
        var depth = 0;
        var data = EmbeddedResourceReader.Read<Runner>(filename);
        if (data.Length > 0)
        {
            foreach (var item in data)
            {
                var cmds = item.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (cmds.Length == 2)
                {
                    var cmd = cmds[0];
                    var value = int.Parse(cmds[1]);
                    switch (cmd)
                    {
                        case "forward":
                            position += value;
                            break;
                        case "down":
                            depth += value;
                            break;
                        case "up":
                            depth -= value;
                            break;
                        default:
                            throw new InvalidOperationException();
                    }
                }
            }
        }
        var actual = position * depth;

        actual.Should().Be(expected);
    }

    [Test]
    [Arguments("TestInput", 900L)]
    [Arguments("Input", 1340836560L)]
    public void RunBeta(string filename, long expected)
    {
        var position = 0L;
        var depth = 0L;
        var aim = 0L;
        var data = EmbeddedResourceReader.Read<Runner>(filename);
        if (data.Length > 0)
        {
            foreach (var item in data)
            {
                var cmds = item.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (cmds.Length == 2)
                {
                    var cmd = cmds[0];
                    var value = int.Parse(cmds[1]);
                    switch (cmd)
                    {
                        case "forward":
                            position += value;
                            depth += value * aim;
                            break;
                        case "down":
                            aim += value;
                            break;
                        case "up":
                            aim -= value;
                            break;
                        default:
                            throw new InvalidOperationException();
                    }
                }
            }
        }
        var actual = position * depth;

        actual.Should().Be(expected);
    }
}