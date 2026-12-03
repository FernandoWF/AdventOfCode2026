using Solutions;
using Solutions.Day03;

namespace Tests;

public class Day03SolutionTests
{
    [Fact]
    public void RunPart1_ExampleInput_ReturnsCorrectOutput()
    {
        Assert.Equal(1, Solution.RunPart1(new Input("""
        #...#
        .....
        .....
        .....
        #...#
        """)));
        Assert.Equal(1, Solution.RunPart1(new Input("""
        .....
        .....
        .##..
        .##..
        .....
        """)));
        Assert.Equal(1, Solution.RunPart1(new Input("""
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """)));
        Assert.Equal(2, Solution.RunPart1(new Input("""
        #...#..
        .......
        ..#...#
        .......
        #...#..
        .......
        ..#...#
        """)));
        Assert.Equal(2, Solution.RunPart1(new Input("""
        .##..
        .##.#
        .....
        #.##.
        ..##.
        """)));
        Assert.Equal(5, Solution.RunPart1(new Input("""
        #.#.#
        .....
        #.#.#
        .....
        #.#.#
        """)));
        Assert.Equal(30, Solution.RunPart1(new Input("""
        #####
        #####
        #####
        #####
        #####
        """)));
    }

    [Fact]
    public void RunPart2_ExampleInput_ReturnsCorrectOutput()
    {
        Assert.Equal(1, Solution.RunPart2(new Input("""
        #...#
        .....
        .....
        .....
        #...#
        """)));
        Assert.Equal(1, Solution.RunPart2(new Input("""
        .#...
        ....#
        .....
        #....
        ...#.
        """)));
        Assert.Equal(1, Solution.RunPart2(new Input("""
        ..#..
        .....
        #...#
        .....
        ..#..
        """)));
        Assert.Equal(1, Solution.RunPart2(new Input("""
        ....#..
        .......
        #......
        .......
        ......#
        .......
        ..#....
        """)));
        Assert.Equal(6, Solution.RunPart2(new Input("""
        #..#..#
        .......
        .......
        #..#..#
        .......
        .......
        #..#..#
        """)));
        Assert.Equal(6, Solution.RunPart2(new Input("""
        ..#....
        ....#..
        .#....#
        ...#...
        #....#.
        ..#....
        ....#..
        """)));
        Assert.Equal(5, Solution.RunPart2(new Input("""
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """)));
        Assert.Equal(196, Solution.RunPart2(new Input("""
        #######
        #######
        #######
        #######
        #######
        #######
        #######
        """)));
    }
}
