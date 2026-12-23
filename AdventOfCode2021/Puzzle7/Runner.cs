using AdventOfCode2021.Utils;
using FluentAssertions;
using System.Collections.Concurrent;

namespace AdventOfCode2021.Puzzle7;

public class Runner
{
    [Test]
    [Arguments("TestInput", 37)]
    [Arguments("Input", 357353)]
    public void RunAlpha(string filename, int expected)
    {
        var data = EmbeddedResourceReader.Read<Runner>(filename);
        var positions = data.First().Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        var maxLeft = positions.Min();
        var maxRight = positions.Max();
        var fuelBurnCache = new ConcurrentDictionary<int, int>();

        var minFuel = Enumerable.Range(maxLeft, maxRight - maxLeft + 1)
            .Select(desiredPosition => positions.Sum(x => GetFuelBurn(Math.Abs(x - desiredPosition), fuelBurnCache)))
            .Min();

        var actual = minFuel;
        actual.Should().Be(expected);
        return;

        static int GetFuelBurn(int step, ConcurrentDictionary<int, int> cache)
        {
            return step switch
            {
                0 => 0,
                1 => 1,
                _ => cache.GetOrAdd(step, _ => GetFuelBurn(step - 1, cache) + 1)
            };
        }
    }

    [Test]
    [Arguments("TestInput", 168)]
    [Arguments("Input", 104822130)]
    public void RunBeta(string filename, int expected)
    {
        var data = EmbeddedResourceReader.Read<Runner>(filename);
        var positions = data.First().Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        var maxLeft = positions.Min();
        var maxRight = positions.Max();
        var fuelBurnCache = new ConcurrentDictionary<int, int>();

        var minFuel = Enumerable.Range(maxLeft, maxRight - maxLeft + 1)
            .Select(desiredPosition => positions.Sum(x => GetFuelBurn(Math.Abs(x - desiredPosition), fuelBurnCache)))
            .Min();

        var actual = minFuel;
        actual.Should().Be(expected);
        return;
        
        static int GetFuelBurn(int step, ConcurrentDictionary<int, int> cache)
        {
            return step switch
            {
                0 => 0,
                1 => 1,
                _ => cache.GetOrAdd(step, _ => GetFuelBurn(step - 1, cache) + step)
            };
        }
    }
}