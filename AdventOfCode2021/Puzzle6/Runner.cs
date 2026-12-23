using AdventOfCode2021.Utils;
using FluentAssertions;

namespace AdventOfCode2021.Puzzle6;

public class Runner
{
    [Test]
    [Arguments("TestInput", 5934)]
    [Arguments("Input", 380612)]
    public void RunAlpha(string filename, int expected)
    {
        var data = EmbeddedResourceReader.Read<Runner>(filename);
        var lanternFish = data.First().Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        var daysLeft = 80;

        while (daysLeft > 0)
        {
            var newLanternFish = new List<int>();
            var count = lanternFish.Count;
            for (var i = 0; i < count; i++)
            {
                if (lanternFish[i] == 0)
                {
                    lanternFish[i] = 6;
                    newLanternFish.Add(8);
                }
                else
                {
                    lanternFish[i]--;
                }
            }
            lanternFish.AddRange(newLanternFish);
            daysLeft--;
        }
        var actual = lanternFish.Count;

        actual.Should().Be(expected);
    }

    [Test]
    [Arguments("TestInput", 26984457539L)]
    [Arguments("Input", 1710166656900L)]
    public void RunBeta(string filename, long expected)
    {
        var data = EmbeddedResourceReader.Read<Runner>(filename);
        var lanternFish = data.First().Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        var daysLeft = 256;

        var lanternFishCount = new long[9];
        foreach (var fish in lanternFish)
        {
            lanternFishCount[fish]++;
        }

        while (daysLeft > 0)
        {
            var newLanternFish = lanternFishCount[0];
            for (var i = 1; i <= 8; i++)
            {
                lanternFishCount[i - 1] = lanternFishCount[i];
            }
            lanternFishCount[6] += newLanternFish;
            lanternFishCount[8] = newLanternFish;

            daysLeft--;
        }
        var actual = lanternFishCount.Sum();

        actual.Should().Be(expected);
    }
}