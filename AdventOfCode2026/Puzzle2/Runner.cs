using AdventOfCode2026.Utils;
using FluentAssertions;

namespace AdventOfCode2026.Puzzle2;

public class Runner
{
    [Test]
    [Arguments("TestInput1", 16)]
    [Arguments("TestInput2", 11)]
    [Arguments("TestInput3", 30)]
    [Arguments("TestInput4", 35)]
    [Arguments("Input", 3397)]
    public void RunAlpha(string filename, int expected)
    {
        var routes = EmbeddedResourceReader.Read<Runner>(filename);
        var route = routes[0];
        var distance = 0;
        var travel = TravelWaypoints();
        var pos = -1;
        var nextWaypoint = ' ';
        foreach (var currentTravelPosition in travel)
        {
            if (pos == -1)
            {
                // starting position, no distance to add
                pos++;
                nextWaypoint = route[pos];
                continue;
            }

            distance++;
            if (currentTravelPosition != nextWaypoint)
            {
                // Continue searching for next waypoint.
                continue;
            }

            if (pos == route.Length - 1)
            {
                // End
                break;
            }

            // Move to next waypoint
            pos++;
            nextWaypoint = route[pos];
        }

        distance.Should().Be(expected);
    }

    [Test]
    [Arguments("TestInput", 193050)]
    [Arguments("Input", 301848182)]
    public void RunBeta(string filename, int expected)
    {
        //actual.Should().Be(expected);
    }

    private static IEnumerable<char> TravelWaypoints()
    {
        const string waypoints = "roygbv";
        var chars = waypoints.ToCharArray();
        while (true)
        {
            foreach (var c in chars)
            {
                yield return c;
            }
        }
    }
}