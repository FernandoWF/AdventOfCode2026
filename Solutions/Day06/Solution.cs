namespace Solutions.Day06;

internal sealed partial class Solution : ISolution<Solution, int, string>
{
    public static int RunPart1(Input input)
    {
        var connectedIdsById = ParseConnectedIdsById(input);
        var cornerIds = connectedIdsById
            .Where(pair => pair.Value.Count == 2)
            .Select(pair => pair.Key)
            .ToHashSet();

        var cornerId = cornerIds.First();
        var currentId = connectedIdsById[cornerId].First();
        HashSet<int> visitedIds = [cornerId, currentId];

        do
        {
            var connectedIds = connectedIdsById[currentId];
            currentId = connectedIds.Single(id => connectedIdsById[id].Count < 4 && !visitedIds.Contains(id));
            visitedIds.Add(currentId);
        }
        while (!cornerIds.Contains(currentId));

        var distanceFromEdgeToMiddle = visitedIds.Count / 2;
        var middleId = visitedIds.ElementAt(distanceFromEdgeToMiddle);
        var adjacentIds = connectedIdsById[middleId]
            .Where(visitedIds.Contains)
            .ToArray();

        for (var i = 0; i < distanceFromEdgeToMiddle; i++)
        {
            middleId = connectedIdsById[middleId].Single(id => !visitedIds.Contains(id));
            visitedIds.Add(middleId);

            adjacentIds[0] = connectedIdsById[adjacentIds[0]].Single(id => !visitedIds.Contains(id) && connectedIdsById[id].Contains(middleId));
            visitedIds.Add(adjacentIds[0]);
            adjacentIds[1] = connectedIdsById[adjacentIds[1]].Single(id => !visitedIds.Contains(id) && connectedIdsById[id].Contains(middleId));
            visitedIds.Add(adjacentIds[1]);
        }

        return middleId;
    }

    private static Dictionary<int, HashSet<int>> ParseConnectedIdsById(Input input)
    {
        Dictionary<int, HashSet<int>> connectedIdsById = [];

        foreach (var line in input.Lines)
        {
            var parts = line.Split('-');
            var id = int.Parse(parts[0]);
            var connectedIds = parts[1]
                .Split(',')
                .Select(int.Parse)
                .ToHashSet();

            if (connectedIdsById.TryGetValue(id, out var existingConnectedIds))
            {
                foreach (var connectedId in connectedIds)
                {
                    existingConnectedIds.Add(connectedId);
                }
            }
            else
            {
                connectedIdsById.Add(id, connectedIds);
            }

            foreach (var connectedId in connectedIds)
            {
                if (connectedIdsById.TryGetValue(connectedId, out existingConnectedIds))
                {
                    existingConnectedIds.Add(id);
                }
                else
                {
                    connectedIdsById.Add(connectedId, [id]);
                }
            }
        }

        return connectedIdsById;
    }

    static string ISolution<Solution, int, string>.RunPart2(Input input) => RunPart2(input);

    public static string RunPart2(Input input, int id1X = 30, int id1Y = 47, int id2X = 59, int id2Y = 29, int id3X = 35, int id3Y = 56, int targetId = 2026)
    {
        var connectedIdsById = ParseConnectedIdsById(input);
        var cornerIds = connectedIdsById
            .Where(pair => pair.Value.Count == 2)
            .Select(pair => pair.Key)
            .ToHashSet();

        Dictionary<int, (int X, int Y)> provisionalCoordinatesById = [];
        bool WasVisited(int id) => provisionalCoordinatesById.ContainsKey(id);

        // First row
        var firstIdInCurrentRow = cornerIds.First();
        provisionalCoordinatesById.Add(firstIdInCurrentRow, (0, 0));
        var currentId = connectedIdsById[firstIdInCurrentRow].First();
        var currentX = 1;
        var currentY = 0;
        provisionalCoordinatesById.Add(currentId, (currentX, currentY));

        while (!cornerIds.Contains(currentId))
        {
            var connectedIds = connectedIdsById[currentId];
            currentId = connectedIds.Single(id => !WasVisited(id) && connectedIdsById[id].Count < 4);
            provisionalCoordinatesById.Add(currentId, (++currentX, currentY));
        }

        var lastIdInCurrentRow = currentId;
        var firstIdInNextRow = connectedIdsById[firstIdInCurrentRow].Single(id => !WasVisited(id));
        var lastIdInNextRow = connectedIdsById[lastIdInCurrentRow].Single(id => !WasVisited(id));

        // Remaining rows
        while (currentId != lastIdInNextRow)
        {
            currentX = 0;
            currentY++;
            provisionalCoordinatesById.Add(firstIdInNextRow, (currentX, currentY));

            var nextIdConnectionCount = cornerIds.Contains(firstIdInNextRow) ? 3 : 4;
            currentId = connectedIdsById[firstIdInNextRow].Single(id => !WasVisited(id) && connectedIdsById[id].Count == nextIdConnectionCount);
            provisionalCoordinatesById.Add(currentId, (++currentX, currentY));

            firstIdInCurrentRow = firstIdInNextRow;
            lastIdInCurrentRow = lastIdInNextRow;

            if (!cornerIds.Contains(firstIdInNextRow))
            {
                firstIdInNextRow = connectedIdsById[firstIdInCurrentRow].Single(id => !WasVisited(id));
                lastIdInNextRow = connectedIdsById[lastIdInCurrentRow].Single(id => !WasVisited(id) && connectedIdsById[id].Count(connectedId => WasVisited(connectedId)) == 0);
            }

            while (currentId != lastIdInCurrentRow)
            {
                var connectedIds = connectedIdsById[currentId];
                currentId = connectedIds.Single(id => !WasVisited(id) && connectedIdsById[id].Count(connectedId => WasVisited(connectedId)) == 2);
                provisionalCoordinatesById.Add(currentId, (++currentX, currentY));
            }
        }

        // Last visited id is the corner opposite from origin, thus maximum coordinates
        var maximumProvisionalCoordinate = provisionalCoordinatesById[currentId].X;

        var (transformation, offset) = CoordinatesTransformation.All
            .Select(transformation =>
            {
                var (transformedProvisionalId1X, transformedProvisionalId1Y) = transformation(provisionalCoordinatesById[1], maximumProvisionalCoordinate);
                var offset = (X: id1X - transformedProvisionalId1X, Y: id1Y - transformedProvisionalId1Y);

                return (transformation, offset);
            })
            .Single(tuple =>
            {
                var (transformation, offset) = tuple;
                var (transformedProvisionalId2X, transformedProvisionalId2Y) = transformation(provisionalCoordinatesById[2], maximumProvisionalCoordinate);
                var (transformedProvisionalId3X, transformedProvisionalId3Y) = transformation(provisionalCoordinatesById[3], maximumProvisionalCoordinate);

                return transformedProvisionalId2X + offset.X == id2X && transformedProvisionalId2Y + offset.Y == id2Y
                    && transformedProvisionalId3X + offset.X == id3X && transformedProvisionalId3Y + offset.Y == id3Y;
            });

        var (transformedTargetIdX, transformedTargetIdY) = transformation(provisionalCoordinatesById[targetId], maximumProvisionalCoordinate);

        return $"{transformedTargetIdY + offset.Y},{transformedTargetIdX + offset.X}";
    }
}
