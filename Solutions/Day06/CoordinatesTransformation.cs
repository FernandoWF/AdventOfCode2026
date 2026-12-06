namespace Solutions.Day06;

internal static class CoordinatesTransformation
{
    public static Func<(int X, int Y), int, (int X, int Y)>[] All =
    [
        ApplyIdentity,
        ApplyRotationClockwise,
        ApplyRotationCounterClockwise,
        ApplyRotation180,
        ApplyReflectionOverX,
        ApplyReflectionOverY,
        ApplyReflectionOverDiagonal,
        ApplyReflectionOverDiagonalWithRotation180
    ];

    private static (int X, int Y) ApplyIdentity((int X, int Y) coordinates, int maximumProvisionalCoordinate)
    {
        return (coordinates.X, coordinates.Y);
    }

    private static (int X, int Y) ApplyRotationClockwise((int X, int Y) coordinates, int maximumProvisionalCoordinate)
    {
        return (maximumProvisionalCoordinate - coordinates.Y, coordinates.X);
    }

    private static (int X, int Y) ApplyRotationCounterClockwise((int X, int Y) coordinates, int maximumProvisionalCoordinate)
    {
        return (coordinates.Y, maximumProvisionalCoordinate - coordinates.X);
    }

    private static (int X, int Y) ApplyRotation180((int X, int Y) coordinates, int maximumProvisionalCoordinate)
    {
        return (maximumProvisionalCoordinate - coordinates.X, maximumProvisionalCoordinate - coordinates.Y);
    }

    private static (int X, int Y) ApplyReflectionOverX((int X, int Y) coordinates, int maximumProvisionalCoordinate)
    {
        return (coordinates.X, maximumProvisionalCoordinate - coordinates.Y);
    }

    private static (int X, int Y) ApplyReflectionOverY((int X, int Y) coordinates, int maximumProvisionalCoordinate)
    {
        return (maximumProvisionalCoordinate - coordinates.X, coordinates.Y);
    }

    private static (int X, int Y) ApplyReflectionOverDiagonal((int X, int Y) coordinates, int maximumProvisionalCoordinate)
    {
        return (coordinates.Y, coordinates.X);
    }

    private static (int X, int Y) ApplyReflectionOverDiagonalWithRotation180((int X, int Y) coordinates, int maximumProvisionalCoordinate)
    {
        return (maximumProvisionalCoordinate - coordinates.Y, maximumProvisionalCoordinate - coordinates.X);
    }
}
