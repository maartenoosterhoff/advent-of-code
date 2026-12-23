using AdventOfCode2021.Utils;
using FluentAssertions;

namespace AdventOfCode2021.Puzzle5;

public class Runner
{
    [Test]
    [Arguments("TestInput", 5)]
    [Arguments("Input", 4655)]
    public void RunAlpha(string filename, int expected)
    {
        var data = EmbeddedResourceReader.Read<Runner>(filename);
        var lines = data.Select(x => new LineA(x)).ToList();
        var max = lines.Max(x => Max(x.Begin.X, x.Begin.Y, x.End.X, x.End.Y)) + 1;
        var field = new FieldA(max);

        foreach (var line in lines)
        {
            field.MarkLine(line);
        }

        var pointsWithTwoPointOverlap = field.Count(2);
        var actual = pointsWithTwoPointOverlap;

        actual.Should().Be(expected);
        return;

        static int Max(params int[] values)
        {
            return values.Max();
        }
    }

    [Test]
    [Arguments("TestInput", 12)]
    [Arguments("Input", 20500)]
    public void RunBeta(string filename, int expected)
    {
        var data = EmbeddedResourceReader.Read<Runner>(filename);

        var lines = data.Select(x => new LineB(x)).ToList();
        var max = lines.Max(x => Max(x.Begin.X, x.Begin.Y, x.End.X, x.End.Y)) + 1;
        var field = new FieldB(max);

        foreach (var line in lines)
        {
            field.MarkLine(line);
        }

        var pointsWithTwoPointOverlap = field.Count(2);
        var actual = pointsWithTwoPointOverlap;

        actual.Should().Be(expected);
        return;

        static int Max(params int[] values)
        {
            return values.Max();
        }
    }
}

public class FieldA
{
    private readonly string[] _field;
    private readonly int _max;

    public FieldA(int max)
    {
        _max = max;
        _field = Enumerable.Range(0, max).Select(_ => new string('0', max)).ToArray();
    }

    public void MarkLine(LineA lineA)
    {
        foreach (var point in lineA.GetPoints())
        {
            var fieldLine = _field[point.Y].ToCharArray();
            var posValue = int.Parse(fieldLine[point.X].ToString());
            posValue++;
            fieldLine[point.X] = posValue.ToString()[0];
            _field[point.Y] = new string(fieldLine);
        }
    }

    public int Count(int minimumValue)
    {
        return _field.Sum(x => x.ToCharArray().Select(y => int.Parse(y.ToString())).Count(y => y >= minimumValue));
    }
}

public class FieldB
{
    private readonly string[] _field;
    private readonly int _max;

    public FieldB(int max)
    {
        _max = max;
        _field = Enumerable.Range(0, max).Select(_ => new string('0', max)).ToArray();
    }

    public void MarkLine(LineB lineA)
    {
        foreach (var point in lineA.GetPoints())
        {
            var fieldLine = _field[point.Y].ToCharArray();
            var posValue = int.Parse(fieldLine[point.X].ToString());
            posValue++;
            fieldLine[point.X] = posValue.ToString()[0];
            _field[point.Y] = new string(fieldLine);
        }
    }

    public int Count(int minimumValue)
    {
        return _field.Sum(x => x.ToCharArray().Select(y => int.Parse(y.ToString())).Count(y => y >= minimumValue));
    }
}

public class LineA
{
    public Point Begin { get; }
    public Point End { get; }

    public LineA(string data)
    {
        const string marker = " -> ";
        var points = data.Replace(marker, ",").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        Begin = new Point(points[0], points[1]);
        End = new Point(points[2], points[3]);
    }

    public bool IsHorizontal => Begin.Y == End.Y;
    public bool IsVertical => Begin.X == End.X;

    public IEnumerable<Point> GetPoints()
    {
        if (IsHorizontal && !IsVertical)
        {
            var step = Begin.X < End.X ? 1 : -1;
            for (var x = Begin.X; x != End.X; x += step)
            {
                yield return new Point(x, Begin.Y);
            }
            yield return new Point(End.X, End.Y);
        }
        if (!IsHorizontal && IsVertical)
        {
            var step = Begin.Y < End.Y ? 1 : -1;
            for (var y = Begin.Y; y != End.Y; y += step)
            {
                yield return new Point(Begin.X, y);
            }
            yield return new Point(End.X, End.Y);
        }
    }
}

public class Point
{
    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public int X { get; }
    public int Y { get; }
}

public class LineB
{
    public Point Begin { get; }
    public Point End { get; }

    public LineB(string data)
    {
        const string marker = " -> ";
        var points = data.Replace(marker, ",").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        Begin = new Point(points[0], points[1]);
        End = new Point(points[2], points[3]);
    }

    public bool IsHorizontal => Begin.Y == End.Y;
    public bool IsVertical => Begin.X == End.X;

    public IEnumerable<Point> GetPoints()
    {
        if (IsHorizontal && IsVertical)
        {
            yield return Begin;
        }

        if (IsHorizontal && !IsVertical)
        {
            var step = Begin.X < End.X ? 1 : -1;
            for (var x = Begin.X; x != End.X; x += step)
            {
                yield return new Point(x, Begin.Y);
            }
            yield return new Point(End.X, End.Y);
        }

        if (!IsHorizontal && IsVertical)
        {
            var step = Begin.Y < End.Y ? 1 : -1;
            for (var y = Begin.Y; y != End.Y; y += step)
            {
                yield return new Point(Begin.X, y);
            }
            yield return new Point(End.X, End.Y);
        }

        var xdelta = End.X - Begin.X;
        var ydelta = End.Y - Begin.Y;
        if (Math.Abs(xdelta) == Math.Abs(ydelta))
        {
            // Diagonal, 45 degrees angle
            var xstep = Math.Sign(xdelta);
            var ystep = Math.Sign(ydelta);
            var totalSteps = xdelta * xstep;

            for (var step = 0; step <= totalSteps; step++)
            {
                yield return new Point(Begin.X + step * xstep, Begin.Y + step * ystep);
            }
        }
    }
}