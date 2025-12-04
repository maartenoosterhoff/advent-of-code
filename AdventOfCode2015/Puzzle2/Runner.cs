using AdventOfCode2015.Utils;
using FluentAssertions;

namespace AdventOfCode2015.Puzzle2;

public class Runner
{
    [Test]
    [Arguments("TestInput", 58)]
    [Arguments("Input", 1586300)]
    public void RunAlpha(string filename, int expected)
    {
        var actual = Execute(filename).Sum(x => x.WrappingPaperArea);
        actual.Should().Be(expected);
    }

    [Test]
    [Arguments("TestInput", 34)]
    [Arguments("Input", 3737498)]
    public void RunBeta(string filename, int expected)
    {
        var actual = Execute(filename).Sum(x => x.RibbonLength);
        actual.Should().Be(expected);
    }

    private static IEnumerable<PresentDimensions> Execute(string filename)
    {
        var lines = EmbeddedResourceReader.Read<Runner>(filename);

        return lines
                .Where(x => !string.IsNullOrEmpty(x))
                .Select(PresentDimensions.Parse);
    }

    private sealed record PresentDimensions(int Dim1, int Dim2, int Dim3)
    {
        public static PresentDimensions Parse(string data)
        {
            var dims = data.Split('x')
                .Select(int.Parse)
                .OrderBy(x => x)
                .ToArray();
            return new PresentDimensions(dims[0], dims[1], dims[2]);
        }

        public int WrappingPaperArea => 2 * Dim1 * Dim2 + 2 * Dim1 * Dim3 + 2 * Dim2 * Dim3 + Dim1 * Dim2;

        public int RibbonLength => Dim1 + Dim1 + Dim2 + Dim2 + Dim1 * Dim2 * Dim3;
    }
}