namespace AdventOfCode2026;
public record Coordinate(int x, int y);

public class day3
{

    private static IEnumerable<int> AllIndexesOf(string text, char target)
    {
        int index = text.IndexOf(target);
        while (index != -1)
        {
            yield return index;
            index = text.IndexOf(target, index + 1);
        }
    }

    private static void Solve1()
    {
        string[] lines = File.ReadAllLines("input/input_day3.txt");

        List<(Coordinate, Coordinate, Coordinate, Coordinate)> squares = new();

        for(int i = 0; i < lines.Length; i++)
        {
            int[] trees = AllIndexesOf(lines[i], '#').ToArray();
         
            // Get every pair of trees in current line
            List<(int, int)> pairs = trees
                .SelectMany((first, index) => trees
                    .Skip(index + 1)
                    .Select(second => (first, second)))
                .ToList();
            
            // Check for each pair if other corners are trees as well
            foreach(var pair in pairs)
            {
                int distance = Math.Abs(pair.Item2 - pair.Item1);
                if(lines.Length > i + distance)
                {
                    if(lines[i + distance][pair.Item1] == '#' && lines[i + distance][pair.Item2] == '#')
                    {
                        Coordinate a = new(i, pair.Item1);
                        Coordinate b = new(i, pair.Item2);
                        Coordinate c = new(i + distance, pair.Item1);
                        Coordinate d = new(i + distance, pair.Item2);
                        squares.Add((a, b, c, d));
                    }
                }
            }

        }

        Console.WriteLine(squares.Count);

    }

    private static double GetDistance(Coordinate a, Coordinate b)
    {
        int dx = Math.Abs(b.x - a.x);
        int dy = Math.Abs(b.y - a.y);
        double distance = Math.Pow(Math.Pow(dx, 2) + Math.Pow(dy, 2), 0.5);
        return distance;
    }

    private static void Solve2()
    {
        string[] lines = File.ReadAllLines("input/input_day3.txt");

        HashSet<string> squares = new();
        
        // Find all trees
        List<Coordinate> trees = new();

        for(int y = 0; y < lines.Length; y++)
        {
            for(int x = 0; x < lines[y].Length; x++)
            {
                if(lines[y][x] == '#') trees.Add(new(x, y));
            }
        }

        // Find distance between each tree
        Dictionary<(Coordinate, Coordinate), double> treeDistances = new();
        for(int a = 0; a < trees.Count; a++)
        {
            for(int b = 0; b < trees.Count; b++)
            {
                if(a == b) continue;
                if(treeDistances.ContainsKey((trees[b], trees[a]))) continue;

                treeDistances.Add((trees[a], trees[b]), GetDistance(trees[a], trees[b]));
            }
        }

        // Group distances for same length with at least 4 coordPairs
        var groupedDistances = treeDistances
            .GroupBy(tree => tree.Value)
            .Where(g => g.Count() >= 4)
            .ToList();
        

        // Each group with same distance pairs
        foreach(var distanceGroup in groupedDistances)
        {
            double sideLength = distanceGroup.Key;

            Dictionary<Coordinate, List<Coordinate>> connections = new();

            // Get all connections
            foreach(var ((coordA, coordB), d) in distanceGroup)
            {
                if(!connections.ContainsKey(coordA)) connections[coordA] = new();
                if(!connections.ContainsKey(coordB)) connections[coordB] = new();

                connections[coordA].Add(coordB);
                connections[coordB].Add(coordA);
            }


            foreach(Coordinate coordA in connections.Keys)
            {
                foreach(Coordinate coordB in connections[coordA])
                {
                    foreach(Coordinate coordC in connections[coordB])
                    {
                        if(coordC == coordA) continue;
                        foreach(Coordinate coordD in connections[coordC])
                        {
                            if(coordD == coordB || coordD == coordA) continue;
                            
                            if (connections[coordD].Contains(coordA))
                            {
                                double expectedDia = sideLength * Math.Sqrt(2);

                                // Match diagonal within small range (rounding errors)
                                if (Math.Abs(GetDistance(coordA, coordC) - expectedDia) < 1e-5 &&
                                    Math.Abs(GetDistance(coordB, coordD) - expectedDia) < 1e-5)
                                {
                                    var points = new[] { coordA, coordB, coordC, coordD }
                                        .OrderBy(c => c.x)
                                        .ThenBy(c => c.y)
                                        .ToArray();
                                    
                                    // Add as string with sorted points to auto-filter duplicates
                                    squares.Add($"{points[0].x},{points[0].y} | {points[1].x},{points[1].y} | {points[2].x},{points[2].y} | {points[3].x},{points[3].y}");
                                }
                            } 
                        }
                    }
                }
            }

        }

        Console.WriteLine(squares.Count);
    }

    public static void Solve()
    {
        Solve1();
        Solve2();
    }

}
