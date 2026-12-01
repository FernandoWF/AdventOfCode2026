using Solutions;
using System.Diagnostics;

static async Task RunSolution<TSolution>() where TSolution : ISolution
{
    var input = await InputFetcher.Fetch<TSolution>();

    var stopwatch = new Stopwatch();
    Console.WriteLine("========== Part 1 ==========");

    stopwatch.Start();
    var output = TSolution.RunPart1(input);
    stopwatch.Stop();

    Console.WriteLine(output);
    Console.WriteLine($"Elapsed time: {stopwatch.Elapsed}");

    Console.WriteLine();
    Console.WriteLine("========== Part 2 ==========");

    stopwatch.Restart();
    output = TSolution.RunPart2(input);
    stopwatch.Stop();

    Console.WriteLine(output);
    Console.WriteLine($"Elapsed time: {stopwatch.Elapsed}");
}

await RunSolution<Solutions.Day01.Solution>();
