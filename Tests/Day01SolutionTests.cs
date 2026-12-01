using Solutions;
using Solutions.Day01;

namespace Tests;

public class Day01SolutionTests
{
    private static readonly Input ExampleInput = new("""
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """);

    [Fact]
    public void RunPart1_ExampleInput_ReturnsCorrectOutput()
    {
        Assert.Equal(186276, Solution.RunPart1(ExampleInput));
    }

    [Fact]
    public void RunPart2_ExampleInput_ReturnsCorrectOutput()
    {
        Assert.Equal(193050, Solution.RunPart2(ExampleInput));
    }
}
