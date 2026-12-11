using Aoc.Helpers;

namespace Aoc.Solution.Y2026;

public sealed class Day06() : IPuzzle
{
    public int Year => 2026;

    public int Day => 6;

    public string Part1(string input)
    {
        var connections = Parse(input);
        var corners = connections.Where(c => c.Value.Count == 2).Select(c => c.Key);
        HashSet<int> visited = [..corners];
        HashSet<int> check = corners.SelectMany(c => connections[c]).ToHashSet();
        while (check.Count > 1)
        {
            visited = visited.Concat(check).ToHashSet();
            check = check.SelectMany(c => connections[c]).Where(c => !visited.Contains(c)).ToHashSet();
        }
        return check.First().ToString();
    }

    public Dictionary<int, (int,int)> ExampleCoords = new()
    {
        {1, (11,20)},
        {2, (10,22)},
        {3, (12,20)}
    };

    public Dictionary<int, (int,int)> ActualCoords = new()
    {
        {1, (47,30)},
        {2, (29,59)},
        {3, (56,35)}
    };

    public string Part2(string input)
    {
        var connections = Parse(input).OrderBy(c => c.Value.Count).ToDictionary();
        var isExample = !connections.ContainsKey(2026);
        var target = isExample ? 7 : 2026;
        var knownCoordinates = new Dictionary<int, (int, int)>(isExample ? ExampleCoords : ActualCoords);
        var corners = connections.Where(c => c.Value.Count == 2)
            .Select(c => c.Key);
        
        var chosenCorner = corners.First();
        var distances = FindDistances(chosenCorner, corners.Where(c => c != chosenCorner), connections)
            .OrderBy(d => d.Value);

        var closestCorner = distances.First();

        var distancesToDesiredPoint = FindDistances(target, [chosenCorner, closestCorner.Key], connections);

        var targetCoordUntranslated = FindCoordinate(distancesToDesiredPoint[chosenCorner], distancesToDesiredPoint[closestCorner.Key], closestCorner.Value);

        var knownCoordinatesUnstranslated = knownCoordinates
            .Select(k =>
            {    
                var d = FindDistances(k.Key, [chosenCorner, closestCorner.Key], connections);
                return new KeyValuePair<int, (int, int)>(k.Key, FindCoordinate(d[chosenCorner], d[closestCorner.Key], closestCorner.Value));
            }).ToDictionary();

        knownCoordinatesUnstranslated.Add(target, targetCoordUntranslated);

        var coord = TranslateTarget(knownCoordinatesUnstranslated, knownCoordinates, target);

        return $"{coord.X},{coord.Y}";
    }

    private (int, int) FindCoordinate(int da, int db, int sideLength) 
    {
        var x = (da - db + sideLength) / 2;
        var y = da - x;
        return (x,y);
    }

    private static Dictionary<int, int> FindDistances(int target, IEnumerable<int> knownCoordinates, Dictionary<int, HashSet<int>> connections)
    {
        var distances = new Dictionary<int,int>();

        foreach (var coord in knownCoordinates)
        {
            HashSet<int> visited = [];
            HashSet<int> check = new([coord]);
            var distance = 0;
            while (!check.Contains(target))
            {
                visited = visited.Concat(check).ToHashSet();
                check = check.SelectMany(c => connections[c]).Where(c => !visited.Contains(c)).ToHashSet();
                distance++;
            }
            distances.Add(coord, distance);
        }
        return distances;
    }

    private static (int X, int Y) TranslateTarget(
        IReadOnlyDictionary<int, (int X, int Y)> local,
        IReadOnlyDictionary<int, (int X, int Y)> known,
        int targetId)
    {
        foreach (var swapAxes in new[] { false, true })
        foreach (var signX in new[] { -1, 1 })
        foreach (var signY in new[] { -1, 1 })
        {
            (int X, int Y) Transform((int X, int Y) point)
            {
                var (x, y) = point;
                return swapAxes
                    ? (signX * y, signY * x)
                    : (signX * x, signY * y);
            }

            var transformed1 = Transform(local[1]);
            var offsetX = known[1].X - transformed1.X;
            var offsetY = known[1].Y - transformed1.Y;

            bool Matches(int id)
            {
                var point = Transform(local[id]);
                return point.X + offsetX == known[id].X
                    && point.Y + offsetY == known[id].Y;
            }

            if (Matches(2) && Matches(3))
            {
                var target = Transform(local[targetId]);
                return (target.X + offsetX, target.Y + offsetY);
            }
        }

        throw new InvalidOperationException("No orientation matches the known coordinates.");
    }

    private static Dictionary<int, HashSet<int>> Parse(string input)
    {
        var parsed = Input.StringList(input)
            .Select(i =>
            {
                var split = i.Split('-');
                var id = int.Parse(split[0]);
                var connections = split[1].Split(',').Select(int.Parse);
                return (id, connections);
            });

        Dictionary<int, HashSet<int>> connectionMap = new();

        foreach (var (id, connections) in parsed)
        {
            if (connectionMap.ContainsKey(id))
            {
                connectionMap[id] = connectionMap[id].Concat(connections).ToHashSet();
            }
            else
            {
                connectionMap[id] = connections.ToHashSet();
            }
            foreach (var connection in connections)
            {
                if (connectionMap.ContainsKey(connection))
                {
                    connectionMap[connection].Add(id);
                }
                else
                {
                    connectionMap[connection] = [id];
                }
            }
        }
        return connectionMap.OrderByDescending(c => c.Value.Count).ToDictionary();
    }
}
