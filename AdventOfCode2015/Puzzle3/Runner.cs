using AdventOfCode2015.Utils;
using FluentAssertions;

namespace AdventOfCode2015.Puzzle3;

public class Runner
{
    [Test]
    [Arguments("TestInput", 4)]
    [Arguments("Input", 2592)]
    public void RunAlpha(string filename, int expected)
    {
        var x = 0;
        var y = 0;
        HashSet<(int, int)> map =
        [
            (0, 0)  // Starting position
        ];
        var count = 1;  // Starting position
        Execute(
            filename,
            c =>
            {
                switch (c)
                {
                    case '<':
                        x -= 1;
                        break;
                    case '>':
                        x += 1;
                        break;
                    case '^':
                        y += 1;
                        break;
                    case 'v':
                        y -= 1;
                        break;
                    default:
                        throw new InvalidOperationException();
                }

                if (map.Add((x, y)))
                {
                    count++;
                }
            }
            );
        count.Should().Be(expected);
    }

    [Test]
    [Arguments("TestInput", 3)]
    [Arguments("Input", 2360)]
    public void RunBeta(string filename, int expected)
    {
        var xs = 0;
        var ys = 0;
        var xrs = 0;
        var yrs = 0;
        HashSet<(int, int)> map =
        [
            (0, 0)  // Starting position
        ];
        var count = 1;  // Starting position
        var santaMoving = true;
        Execute(
            filename,
            c =>
            {
                if (santaMoving)
                {
                    switch (c)
                    {
                        case '<':
                            xs -= 1;
                            break;
                        case '>':
                            xs += 1;
                            break;
                        case '^':
                            ys += 1;
                            break;
                        case 'v':
                            ys -= 1;
                            break;
                        default:
                            throw new InvalidOperationException();
                    }

                    if (map.Add((xs, ys)))
                    {
                        count++;
                    }
                }
                else
                {
                    switch (c)
                    {
                        case '<':
                            xrs -= 1;
                            break;
                        case '>':
                            xrs += 1;
                            break;
                        case '^':
                            yrs += 1;
                            break;
                        case 'v':
                            yrs -= 1;
                            break;
                        default:
                            throw new InvalidOperationException();
                    }

                    if (map.Add((xrs, yrs)))
                    {
                        count++;
                    }
                }

                santaMoving = !santaMoving;
            }
        );
        count.Should().Be(expected);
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