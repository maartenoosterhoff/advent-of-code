using AdventOfCode2015.Utils;
using FluentAssertions;
using System.Drawing;

namespace AdventOfCode2015.Puzzle1;

public class Runner
{
    [Test]
    [Arguments("TestInput", 3)]
    [Arguments("Input", 74)]
    public void RunAlpha(string filename, int expected)
    {
        var floor = 0;
        Execute(
            filename,
            (c) =>
            {
                switch (c)
                {
                    case '(':
                        floor++;
                        break;
                    case ')':
                        floor--;
                        break;
                    default:
                        throw new InvalidOperationException();
                }

            });
        floor.Should().Be(expected);
    }

    [Test]
    [Arguments("TestInput", 1)]
    [Arguments("Input", 1795)]
    public void RunBeta(string filename, int expected)
    {
        var floor = 0;
        var basementIndex = -1;
        var index = 1;
        Execute(
            filename,
            (c) =>
            {
                switch (c)
                {
                    case '(':
                        floor++;
                        break;
                    case ')':
                        floor--;
                        if (floor == -1 && basementIndex == -1)
                        {
                            basementIndex = index;
                        }
                        break;
                    default:
                        throw new InvalidOperationException();
                }

                index++;

            });
        basementIndex.Should().Be(expected);
    }

    private static void Execute(string filename, Action<char> act)
    {
        var lines = EmbeddedResourceReader.Read<Runner>(filename);

        foreach (var c in lines[0])
        {
            act(c);

        }
    }
}