using AdventOfCode2021.Utils;
using FluentAssertions;

namespace AdventOfCode2021.Puzzle3;

public class Runner
{
    [Test]
    [Arguments("TestInput", 198)]
    [Arguments("Input", 2595824)]
    public void RunAlpha(string filename, int expected)
    {
        var data = EmbeddedResourceReader.Read<Runner>(filename);
        var total = data.Length;
        var d = data[0].Length;
        var g = new int[d];
        if (data.Length > 0)
        {
            foreach (var item in data)
            {
                for (var i = 0; i < d; i++)
                {
                    if (item[i] == '1')
                    {
                        g[i]++;
                    }
                }
            }
        }

        var g2 = string.Empty;
        var e2 = string.Empty;
        for (var i = 0; i < d; i++)
        {
            var o = g[i];
            var z = total - o;
            if (o > z)
            {
                g2 += "1";
                e2 += "0";
            }
            else
            {
                g2 += "0";
                e2 += "1";
            }
        }
        var gamma = Convert.ToInt32(g2, 2);
        var epsilon = Convert.ToInt32(e2, 2);
        var actual = gamma * epsilon;

        actual.Should().Be(expected);
    }

    [Test]
    [Arguments("TestInput", 230L)]
    [Arguments("Input", 2135254L)]
    public void RunBeta(string filename, long expected)
    {
        var data = EmbeddedResourceReader.Read<Runner>(filename);

        string oxygen = string.Empty;
        {
            var pos = 0;
            var items = data.ToList();
            while (items.Count > 1)
            {
                var count = items.Count;
                var count1s = items
                    .Select(x => x.Substring(pos, 1))
                    .Count(x => x == "1");
                var count0s = count - count1s;
                if (count0s == count1s)
                {
                    items = items.Where(x => x.Substring(pos, 1) == "1").ToList();
                }
                else
                {
                    var v = count1s > count0s ? "1" : "0";
                    items = items.Where(x => x.Substring(pos, 1) == v).ToList();
                }

                pos++;
            }
            oxygen = items[0];
        }

        var co2 = string.Empty;
        {
            var pos = 0;
            var items = data.ToList();
            while (items.Count > 1)
            {
                var count = items.Count;
                var count1s = items
                    .Select(x => x.Substring(pos, 1))
                    .Count(x => x == "1");
                var count0s = count - count1s;
                if (count0s == count1s)
                {
                    items = items.Where(x => x.Substring(pos, 1) == "0").ToList();
                }
                else
                {
                    var v = count1s > count0s ? "0" : "1";
                    items = items.Where(x => x.Substring(pos, 1) == v).ToList();
                }
                pos++;
            }
            co2 = items[0];
        }
        var oxygenv = Convert.ToInt64(oxygen, 2);
        var co2v = Convert.ToInt64(co2, 2);
        var actual = oxygenv * co2v;

        actual.Should().Be(expected);
    }
}