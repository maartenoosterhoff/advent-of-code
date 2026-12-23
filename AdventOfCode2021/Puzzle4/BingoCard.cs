namespace AdventOfCode2021.Puzzle4;

public class BingoCard
{
    private readonly List<List<Entry>> _data;
    private readonly int _dimension;

    private int _lastScratch = -1;

    private class Entry
    {
        public Entry(int value)
        {
            Value = value;
        }

        public int Value { get; }
        public bool IsScratched { get; set; }
    }

    public static BingoCard Parse(string[] data)
    {
        var numbers = data
            .Select(x => x
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToList()
            )
            .ToList();
        return new BingoCard(numbers);
    }

    private BingoCard(List<List<int>> data)
    {
        foreach (var items in data)
        {
            if (items.Count != data.Count)
            {
                throw new ArgumentException("Data is invalid.", nameof(data));
            }
        }

        _data = data
            .Select(x => x.Select(y => new Entry(y)).ToList())
            .ToList();
        _dimension = data.Count;
    }

    public void Scratch(int value)
    {
        foreach (var items in _data)
        {
            foreach (var item in items)
            {
                if (item.Value == value)
                {
                    item.IsScratched = true;
                    _lastScratch = value;
                }
            }
        }
    }

    public bool HasBingo()
    {
        // Rows
        if (_data.Any(x => x.All(y => y.IsScratched)))
        {
            return true;
        }

        // Columns
        for (var i = 0; i < _dimension; i++)
        {
            if (_data.All(x => x[i].IsScratched))
            {
                return true;
            }
        }

        // Diagonal
        var isDiagonal = true;
        for (var i = 0; i < _dimension; i++)
        {
            if (!_data[i][i].IsScratched ||
                !_data[i][_dimension - i - 1].IsScratched
               )
            {
                isDiagonal = false;
                break;
            }
        }

        return isDiagonal;
    }

    public int CalculateScore()
    {
        return _data.Sum(x => x.Where(y => !y.IsScratched).Sum(y => y.Value)) * _lastScratch;
    }
}