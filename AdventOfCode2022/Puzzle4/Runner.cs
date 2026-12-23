using AdventOfCode2022.Utils;
using FluentAssertions;

namespace AdventOfCode2022.Puzzle4;

public class Runner
{
    [Test]
    [Arguments("TestInput", 2L)]
    [Arguments("Input", 485L)]
    public void RunAlpha(string filename, long expected)
    {
        var actual = Execute(filename, CheckType.Contains);
        actual.Should().Be(expected);
    }

    [Test]
    [Arguments("TestInput", 4L)]
    [Arguments("Input", 857L)]
    public void RunBeta(string filename, long expected)
    {
        var actual = Execute(filename, CheckType.HasOverlap);
        actual.Should().Be(expected);
    }

    private static long Execute(string filename, CheckType checkType)
    {
        var lines = EmbeddedResourceReader.Read<Runner>(filename);

        long score = 0;
        foreach (var line in lines)
        {
            var pair = line.Split(',');
            var range1 = SectionRange.Parse(pair[0]);
            var range2 = SectionRange.Parse(pair[1]);

            if (checkType == CheckType.Contains)
            {
                if (range1.Contains(range2) || range2.Contains(range1))
                {
                    score++;
                }
            }
            else if (checkType == CheckType.HasOverlap)
            {
                if (range1.HasOverlap(range2) || range2.HasOverlap(range1))
                {
                    score++;
                }
            }
        }

        return score;
    }

    public enum CheckType
    {
        Contains,
        HasOverlap
    }

    public class SectionRange
    {
        private readonly int _start;
        private readonly int _stop;

        public SectionRange(int start, int stop)
        {
            _start = start;
            _stop = stop;
        }

        public static SectionRange Parse(string value)
        {
            var numbers = value.Split('-').ToArray();
            return new(int.Parse(numbers[0]), int.Parse(numbers[1]));
        }

        public bool Contains(SectionRange other)
        {
            if (other._start >= this._start &&
                    other._stop <= this._stop)
            {
                return true;
            }

            return false;
        }

        public bool HasOverlap(SectionRange other)
        {
            var otherIsBefore = other._stop < this._start;
            var otherIsAfter = other._start > this._stop;

            return !(otherIsBefore || otherIsAfter);
        }
    }
}