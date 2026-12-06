using Solutions;
using Solutions.Day06;

namespace Tests;

public class Day06SolutionTests
{
    private static readonly Input ExampleInput = new("""
        7-8
        6-9,8
        1-4,6
        5-7,6,2
        9-2,4
        3-1
        8-3
        """);

    [Fact]
    public void RunPart1_ExampleInput_ReturnsCorrectOutput()
    {
        Assert.Equal(6, Solution.RunPart1(ExampleInput));
    }

    [Fact]
    public void RunPart2_ExampleInput_ReturnsCorrectOutput()
    {
        Assert.Equal("12,22", Solution.RunPart2(ExampleInput, id1X: 20, id1Y: 11, id2X: 22, id2Y: 10, id3X: 20, id3Y: 12, targetId: 7));
        Assert.Equal("9,13", Solution.RunPart2(new Input("""
            4-1,9
            1-4,6,3
            3-1,8,10
            10-3,11
            9-4,6,2
            6-1,9,8,5
            8-3,6,11,7
            11-10,8,12
            2-9,5,13
            5-6,2,7,14
            7-8,5,12,15
            12-11,7,0
            13-2,14
            14-5,13,15
            15-7,14,0
            0-12,15
            """), id1X: 10, id1Y: 9, id2X: 12, id2Y: 10, id3X: 10, id3Y: 8, targetId: 14));
    }
}
