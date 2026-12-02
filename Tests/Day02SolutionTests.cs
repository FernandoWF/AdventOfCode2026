using Solutions;
using Solutions.Day02;

namespace Tests;

public class Day02SolutionTests
{
    [Fact]
    public void RunPart1_ExampleInput_ReturnsCorrectOutput()
    {
        Assert.Equal(16, Solution.RunPart1(new Input("obbvb")));
        Assert.Equal(11, Solution.RunPart1(new Input("roygbv")));
        Assert.Equal(30, Solution.RunPart1(new Input("vbgyor")));
        Assert.Equal(35, Solution.RunPart1(new Input("vvvvvv")));
    }

    [Fact]
    public void RunPart2_ExampleInput_ReturnsCorrectOutput()
    {
        Assert.Equal(32, Solution.RunPart2(new Input("rybryb")));
        Assert.Equal(33, Solution.RunPart2(new Input("vrvbvg")));
        Assert.Equal(55, Solution.RunPart2(new Input("groovyyoyo")));
        Assert.Equal(103, Solution.RunPart2(new Input("roygbvroygbvroygbv")));
    }
}
