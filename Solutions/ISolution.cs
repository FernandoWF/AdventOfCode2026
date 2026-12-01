namespace Solutions;

internal interface ISolution
{
    static abstract string RunPart1(Input input);
    static abstract string RunPart2(Input input);
}

internal interface ISolution<TSelf, TOutput1, TOutput2> : ISolution
    where TSelf : ISolution<TSelf, TOutput1, TOutput2>
    where TOutput1 : notnull
    where TOutput2 : notnull
{
    static abstract new TOutput1 RunPart1(Input input);
    static abstract new TOutput2 RunPart2(Input input);

    static string ISolution.RunPart1(Input input) => TSelf.RunPart1(input).ToString()!;
    static string ISolution.RunPart2(Input input) => TSelf.RunPart2(input).ToString()!;
}
