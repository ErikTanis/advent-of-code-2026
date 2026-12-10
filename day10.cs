namespace AdventOfCode2026;

public class day10
{
    
    private static char[,] To2DArray(string region)
    {
        string[] lines = region.Split("\n", StringSplitOptions.RemoveEmptyEntries);
        char[,] grid = new char[lines.Length, lines.Max(l => l.Length)];
        for(int y = 0; y < lines.Length; y++)
            for(int x = 0; x < lines[y].Length; x++) 
                grid[y, x] = lines[y][x];
        
        return grid;
    }

    private static void Solve1()
    {
        char[][,] regions = [.. File.ReadAllText("input/input_day10.txt")
            .Replace("\r", "")
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(To2DArray)];

        Console.WriteLine(regions.Count());

        long total = 1;

        foreach (var region in regions)
        {
            List<(int x, int y)> robots = [];
            List<(int x, int y)> shelters = [];

            int height = region.GetLength(0);
            int width = region.GetLength(1);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (region[y, x] == '@') robots.Add((x, y));
                    if (region[y, x] == 'S') shelters.Add((x, y));
                }
            }

            int[,] distances = new int[robots.Count, shelters.Count];

            for (int i = 0; i < robots.Count; i++)
            {
                for (int j = 0; j < shelters.Count; j++)
                    distances[i, j] = int.MaxValue;

                Queue<(int x, int y, int distance)> queue = new();
                HashSet<(int x, int y)> visited = [];

                queue.Enqueue((robots[i].x, robots[i].y, 0));
                visited.Add((robots[i].x, robots[i].y));

                while (queue.TryDequeue(out var curr))
                {
                    int shelterIndex = shelters.FindIndex(s => s.x == curr.x && s.y == curr.y);
                    if (shelterIndex >= 0)
                        distances[i, shelterIndex] = curr.distance;

                    (int, int)[] neighbours = [ (0, -1), (1, 0), (0, 1), (-1, 0) ];
                    foreach (var (dx, dy) in neighbours)
                    {
                        int nextX = curr.x + dx;
                        int nextY = curr.y + dy;

                        if (nextX < 0 || nextX >= width || nextY < 0 || nextY >= height)
                            continue;

                        char tile = region[nextY, nextX];
                        if (tile != '.' && tile != '@' && tile != 'S')
                            continue;

                        if (visited.Add((nextX, nextY)))
                            queue.Enqueue((nextX, nextY, curr.distance + 1));
                    }
                }
            }

            int regionTotal = 0;
            for(int y = 0; y < distances.GetLength(0); y++)
            {
                int min = int.MaxValue;
                for(int x = 0; x < distances.GetLength(1); x++)
                    min = Math.Min(min, distances[y,x]);
                regionTotal += min;
            }
            total *= regionTotal;
        }
        Console.WriteLine(total);
    }

    private static void Solve2()
    {
        
    }

    public static void Solve()
    {
        Solve1();
        Solve2();
    }

}