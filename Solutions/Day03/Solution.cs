namespace Solutions.Day03;

internal sealed class Solution : ISolution<Solution, int, int>
{
    public static int RunPart1(Input input)
    {
        var map = input.ToMatrix(character => character == '#');
        var maximumSquareSize = map.Width;
        var squareCount = 0;

        for (var size = 2; size <= maximumSquareSize; size++)
        {
            var axialTranslationCount = maximumSquareSize - size + 1;

            for (var y = 0; y < axialTranslationCount; y++)
            {
                for (var x = 0; x < axialTranslationCount; x++)
                {
                    if (map[x, y]
                        && map[x + size - 1, y]
                        && map[x, y + size - 1]
                        && map[x + size - 1, y + size - 1])
                    {
                        squareCount++;
                    }
                }
            }
        }

        return squareCount;
    }

    public static int RunPart2(Input input)
    {
        var map = input.ToMatrix(character => character == '#');
        var maximumSquareSize = map.Width;
        var squareCount = 0;

        for (var size = 2; size <= maximumSquareSize; size++)
        {
            var maximumOffset = maximumSquareSize - size + 1;
            var rotationCount = size - 2;

            for (var rotationOffset = 0; rotationOffset <= rotationCount; rotationOffset++)
            {
                for (var y = 0; y < maximumOffset; y++)
                {
                    for (var x = 0; x < maximumOffset; x++)
                    {
                        if (map[x + rotationOffset, y]
                            && map[x + size - 1, y + rotationOffset]
                            && map[x, y + size - 1 - rotationOffset]
                            && map[x + size - 1 - rotationOffset, y + size - 1])
                        {
                            squareCount++;
                        }
                    }
                }
            }
        }

        return squareCount;
    }
}
