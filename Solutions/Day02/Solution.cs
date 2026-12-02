namespace Solutions.Day02;

internal sealed class Solution : ISolution<Solution, int, int>
{
    private enum Waypoint { Red, Orange, Yellow, Green, Blue, Violet }
    private static readonly int WaypointKindCount = Enum.GetValues<Waypoint>().Length;

    public static int RunPart1(Input input)
    {
        var waypoints = ParseWaypoints(input);

        return GetTravelDistanceFromStart(waypoints);
    }

    private static Waypoint[] ParseWaypoints(Input input)
    {
        return input.Lines[0]
            .Select(character => character switch
            {
                'r' => Waypoint.Red,
                'o' => Waypoint.Orange,
                'y' => Waypoint.Yellow,
                'g' => Waypoint.Green,
                'b' => Waypoint.Blue,
                'v' => Waypoint.Violet,
                _ => throw new ArgumentException($"Input contains invalid character: {character}", nameof(input))
            })
            .ToArray();
    }

    private static int GetTravelDistanceFromStart(IEnumerable<Waypoint> waypoints)
    {
        var currentWaypoint = Waypoint.Red;
        var distanceTraveled = 0;

        foreach (var waypoint in waypoints)
        {
            distanceTraveled += GetDistance(currentWaypoint, waypoint);
            currentWaypoint = waypoint;
        }

        return distanceTraveled;
    }

    private static int GetDistance(Waypoint currentWaypoint, Waypoint targetWaypoint)
    {
        return currentWaypoint == targetWaypoint
            ? WaypointKindCount
            : ((int)targetWaypoint - (int)currentWaypoint + WaypointKindCount) % WaypointKindCount;
    }

    public static int RunPart2(Input input)
    {
        var waypoints = ParseWaypoints(input);
        var countByWaypoint = waypoints
            .CountBy(waypoint => waypoint)
            .ToDictionary();
        var orderedWaypoints = new List<Waypoint>(waypoints.Length);
        var remainingWaypointKinds = waypoints.Distinct().ToHashSet();
        var currentWaypoint = Waypoint.Red;

        while (remainingWaypointKinds.Count > 0)
        {
            var waypointOfMaximumDistance = remainingWaypointKinds.MaxBy(waypoint => GetDistance(currentWaypoint, waypoint));
            for (var i = 0; i < countByWaypoint[waypointOfMaximumDistance]; i++)
            {
                orderedWaypoints.Add(waypointOfMaximumDistance);
            }

            remainingWaypointKinds.Remove(waypointOfMaximumDistance);
            currentWaypoint = waypointOfMaximumDistance;
        }

        return GetTravelDistanceFromStart(orderedWaypoints);
    }
}
