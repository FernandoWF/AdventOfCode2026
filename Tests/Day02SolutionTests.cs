using Solutions;
using Solutions.Day02;

namespace Tests;

public class Day02SolutionTests
{
    private static readonly Input ExampleInput = new("""

        """);

    [Fact]
    public void RunPart1_ExampleInput_ReturnsCorrectOutput()
    {
        Assert.Equal("", Solution.RunPart1(ExampleInput));
    }

    [Fact]
    public void RunPart2_ExampleInput_ReturnsCorrectOutput()
    {
        Assert.Equal("", Solution.RunPart2(ExampleInput));
    }
}
