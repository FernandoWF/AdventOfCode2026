using Solutions;
using Solutions.Day05;

namespace Tests;

public class Day05SolutionTests
{
    private static readonly Input ExampleInput = new("""
        [9] [*9] [/2] [1->9] [oct] [bksp]
        """);

    [Fact]
    public void RunPart1_ExampleInput_ReturnsCorrectOutput()
    {
        Assert.Equal(4268, Solution.RunPart1(ExampleInput));
        Assert.Equal(4268, Solution.RunPart1WithPart2Algorithm(ExampleInput));
    }

    [Fact]
    public void RunPart2_ExampleInput_ReturnsCorrectOutput()
    {
        Assert.Equal(35332647, Solution.RunPart2(ExampleInput));
    }
}
