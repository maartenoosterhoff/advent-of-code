using AdventOfCode2021.Utils;
using FluentAssertions;

namespace AdventOfCode2021.Puzzle4;

public class Runner
{
    [Test]
    [Arguments("TestInput", 4512)]
    [Arguments("Input", 50008)]
    public void RunAlpha(string filename, int expected)
    {
        var data = EmbeddedResourceReader.Read<Runner>(filename);

        var moves = data[0].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
        var pos = 2;
        var bingoCards = new List<BingoCard>();
        while (data.Length >= pos)
        {
            bingoCards.Add(BingoCard.Parse(data.Skip(pos).Take(5).ToArray()));
            pos += 6;
        }

        var moveIdx = 0;
        while (!bingoCards.Any(x => x.HasBingo()))
        {
            foreach (var bingoCard in bingoCards)
            {
                bingoCard.Scratch(moves[moveIdx]);
            }

            moveIdx++;
        }

        var winningBingoCard = bingoCards.First(x => x.HasBingo());
        var actual = winningBingoCard.CalculateScore();

        actual.Should().Be(expected);
    }

    [Test]
    [Arguments("TestInput", 1924)]
    [Arguments("Input", 17408)]
    public void RunBeta(string filename, int expected)
    {
        var data = EmbeddedResourceReader.Read<Runner>(filename);

        var moves = data[0].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
        var pos = 2;
        var bingoCards = new List<BingoCard>();
        while (data.Length >= pos)
        {
            bingoCards.Add(BingoCard.Parse(data.Skip(pos).Take(5).ToArray()));
            pos += 6;
        }

        var moveIdx = 0;
        var prevRoundBingoCards = new List<BingoCard>();
        while (bingoCards.Any())
        {
            prevRoundBingoCards = bingoCards.ToList();
            var bingoCardsToRemove = new List<BingoCard>();
            foreach (var bingoCard in bingoCards)
            {
                bingoCard.Scratch(moves[moveIdx]);
                if (bingoCard.HasBingo())
                {
                    bingoCardsToRemove.Add(bingoCard);
                }
            }

            foreach (var bingoCardToRemove in bingoCardsToRemove)
            {
                bingoCards.Remove(bingoCardToRemove);
            }

            moveIdx++;
        }

        var losingBingoCard = prevRoundBingoCards.First();
        var actual = losingBingoCard.CalculateScore();

        actual.Should().Be(expected);
    }
}