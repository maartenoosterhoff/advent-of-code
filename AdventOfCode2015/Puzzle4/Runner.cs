using System.Security.Cryptography;
using System.Text;
using AdventOfCode2015.Utils;
using FluentAssertions;

namespace AdventOfCode2015.Puzzle4;

public class Runner
{
    private static MD5 _md5 = null!;

    [Before(Class)]
    public static Task Setup(ClassHookContext context, CancellationToken cancellationToken)
    {
        _md5 = MD5.Create();

        return Task.CompletedTask;
    }

    [After(Class)]
    public static Task Teardown(ClassHookContext context, CancellationToken cancellationToken)
    {
        _md5.Dispose();
        _md5 = null!;

        return Task.CompletedTask;
    }

    [Test]
    [NotInParallel]
    [Arguments("TestInput", 609043)]
    [Arguments("Input", 282749)]
    public void RunAlpha(string filename, int expected)
    {
        var actual = 0;
        Execute(
            filename,
            (key, number) => Finder("00000", key, number, out actual));
        actual.Should().Be(expected);
    }

    private static bool Finder(string pattern, string key, int number, out int actual)
    {
        var source = $"{key}{number}";
        var hashInBytes = _md5.ComputeHash(Encoding.UTF8.GetBytes(source));
        var hashInString = System.Convert.ToHexString(hashInBytes).Replace("-", ""); // Even faster
        //var hashInString = BitConverter.ToString(hashInBytes).Replace("-", ""); // Slightly faster
        //var hashInString = string.Join("", hashInBytes.Select(x => x.ToString("x2")));
        if (hashInString.StartsWith(pattern))
        {
            actual = number;
            return true;
        }

        actual = 0;
        return false;
    }

    [Test]
    [NotInParallel]
    [Arguments("TestInput", 6742839)]
    [Arguments("Input", 9962624)]
    public void RunBeta(string filename, int expected)
    {
        var actual = 0;
        Execute(
            filename,
            (key, number) => Finder("000000", key, number, out actual));
        actual.Should().Be(expected);
    }

    private static void Execute(string filename, Func<string, int, bool> finder)
    {
        var lines = EmbeddedResourceReader.Read<Runner>(filename);

        var key = lines[0];
        var pos = 0;
        while (true)
        {
            if (finder(key, pos))
            {
                return;
            }

            pos++;
        }
    }
}