namespace Solutions.Day01;

internal sealed class Solution : ISolution<Solution, int, int>
{
    public static int RunPart1(Input input)
    {
        return input.Lines
            .CountBy(int.Parse)
            .OrderByDescending(pair => pair.Value)
            .Take(3)
            .Aggregate(seed: 1, (total, grouping) => total * grouping.Key);
    }

    public static int RunPart2(Input input)
    {
        return input.Lines
            .CountBy(int.Parse)
            .OrderBy(pair => pair.Value)
            .Take(3)
            .Aggregate(seed: 1, (total, grouping) => total * grouping.Key);
    }
}
