
using System.Diagnostics;

namespace Advent;

public class Problem
{
    string Day;
    int[]? Tests;
    Func<string, int> Solution;
    string DataPath = GetDataPath();

    public Problem(string day, int[]? tests, Func<string, int> solution)
    {
        Day = day;
        Tests = tests;
        Solution = solution;
    }

    static string GetDataPath()
    {
        // Vibecoded
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Advent.sln")))
            dir = dir.Parent;
        return Path.Combine(dir?.FullName ?? AppContext.BaseDirectory, "Data");
    }

    async Task<string> RequestInput()
    {
        var url = $"https://adventofcode.com/2026/day/{Day}/input";

        string secretPath = $"{DataPath}/secret";

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("Cookie", File.ReadAllText(secretPath));

        var response = await new HttpClient().SendAsync(request);
        var content = await response.Content.ReadAsStringAsync();
        return content;
    }

    async Task<string> GetInput()
    {
        string path = $"{DataPath}/inputs/{Day}.txt";

        if (!File.Exists(path))
        {
            string content = await RequestInput();
            File.WriteAllText(path, content);
        }

        string input = File.ReadAllText(path);

        return input;
    }

    string GetTestInput()
    {
        string path  = $"{DataPath}/tests/{Day}.txt";

        string input = File.ReadAllText(path);
        return input;
    }

    public void Test()
    {
        Debug.Assert(Tests is not null, "No tests");

        var testInput = GetTestInput();
        foreach (var test in Tests)
        {
            var solution = Solution(testInput);
            Debug.Assert(solution == test, "Solution is incorrect");
        }
    }

    public async Task Solve()
    {
        Console.WriteLine(Solution(await GetInput()));
    }

    public async Task TestAndSolve()
    {
        Test();
        await Solve();
    }

    public async Task Perf(int samples)
    {
        var input = await GetInput();
        var n = Solution(input);

        var time = Stopwatch.GetTimestamp();

        for (int i = 0; i < samples; i++)
        {
            n += Solution(input);
        }

        var elapsedTime = Stopwatch.GetElapsedTime(time);
        Console.WriteLine($"TOTAL\t{elapsedTime.Microseconds} usec");
        Console.WriteLine($"SINGL\t{elapsedTime.Microseconds / samples} usec");
    }
}