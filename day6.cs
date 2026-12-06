namespace AdventOfCode2026;

public class day6
{
    public record TravelDistance(int Number, int Distance);

    private static int GetDistance(Dictionary<int, HashSet<int>> connections, int start, int goal)
    {
        Queue<TravelDistance> nextPath = new();
        HashSet<int> visited = [start];

        nextPath.Enqueue(new(start, 0));

        while(nextPath.TryDequeue(out TravelDistance current))
        {
            if(current.Number == goal) return current.Distance;

            foreach(var connection in connections[current.Number])
            {
                if (!visited.Contains(connection))
                {
                    visited.Add(connection);
                    nextPath.Enqueue(new(connection, current.Distance + 1));
                }
            }
        }
        return -1;
    }

    private static Dictionary<int, HashSet<int>> GetConnections()
    {
        string[] lines = File.ReadAllLines("input/input_day6.txt");
        Dictionary<int, HashSet<int>> connections = [];
        foreach(var line in lines)
        {
            var splitLine = line.Split("-");
            int source = int.Parse(splitLine[0]);
            int[] destinations = [..splitLine[1].Split(",").Select(int.Parse)];

            if(!connections.ContainsKey(source)) connections.Add(source, []);

            foreach(int destination in destinations)
            {
                connections[source].Add(destination);
                if(!connections.ContainsKey(destination)) connections.Add(destination, []);
                connections[destination].Add(source);
            }
        }
        return connections;
    }

    private static int[,] ReconstructGrid(Dictionary<int, HashSet<int>> connections)
    {
        int[] corners = [..connections.Where(x => x.Value.Count == 2).Select(x => x.Key)];
        int[] edges = [..connections.Where(x => x.Value.Count == 3).Select(x => x.Key)];
        int size = edges.Length / 4 + 2;
        int startCorner = corners[0];
        var grid = new int[size, size];
        
        List<int> placed = [startCorner];
        /* // Create grid from topedge
        List<List<int>> grid = [[..topedge]]; */

        // Set top edge
        grid[0, 0] = startCorner;
        for(int i = 1; i < size - 1; i++)
        {
            grid[i, 0] = connections.Where(x => x.Value.Contains(grid[i-1, 0]) && edges.Contains(x.Key) && !placed.Contains(x.Key)).Select(x => x.Key).First();
            placed.Add(grid[i, 0]);
        }
        grid[size-1, 0] = corners.First(x => connections[grid[size-2, 0]].Contains(x) && !placed.Contains(x));


        // Set side edge
        for(int i = 1; i < size - 1; i++)
        {
            int above = grid[0, i-1];
            grid[0, i] = connections.Where(x => x.Value.Contains(grid[0, i-1]) && edges.Contains(x.Key) && !placed.Contains(x.Key)).Select(x => x.Key).First();
            placed.Add(grid[0, i]);
        }
        grid[0, size-1] = corners.First(x => connections[grid[0, size-2]].Contains(x) && !placed.Contains(x));

        // Fill in grid
        for(int y = 1; y < size; y++)
        {
            for(int x = 1; x < size; x++)
            {
                grid[x, y] = connections.First(c => c.Value.Contains(grid[x, y-1]) && c.Value.Contains(grid[x - 1, y]) && !placed.Contains(c.Key)).Key;
                placed.Add(grid[x, y]);
            }
        }

        return grid;
    }

    private static void Solve1()
    {
        var connections = GetConnections();

        int[] corners = [..connections.Where(x => x.Value.Count == 2).Select(x => x.Key)];

        int middle = connections.First(con => corners.Select(corner => GetDistance(connections, con.Key, corner)).ToHashSet().Count == 1).Key;
        Console.WriteLine(middle);
    }

    private static void Solve2()
    {
        var connections = GetConnections();
        int[] corners = [..connections.Where(x => x.Value.Count == 2).Select(x => x.Key)];
        int[,] grid = ReconstructGrid(connections);
        int size = grid.GetLength(1);

        Dictionary<int, (int, int)> positions = new();
        int[] searchFor = [1, 2, 3, 2026];

        for(int y = 0; y < size; y++)
        {
            for(int x = 0; x < size; x++)
            {
                if(searchFor.Contains(grid[x, y])) positions[grid[x, y]] = (x, y);
            }
        }

        var ID1 = (47, 30);
        var ID2 = (29, 59);
        var ID3 = (56, 35);

        Func<int, int, (int X, int Y)>[] transforms =
        [
            (x, y) => ( x,  y), 
            (x, y) => (-x,  y), 
            (x, y) => ( x, -y), 
            (x, y) => (-x, -y),
            (x, y) => ( y,  x), 
            (x, y) => (-y,  x), 
            (x, y) => ( y, -x), 
            (x, y) => (-y, -x),
        ];

        foreach(var transform in transforms)
        {
            var loc1 = transform(positions[1].Item1, positions[1].Item2);
            int dx = ID1.Item1 - loc1.X;
            int dy = ID1.Item2 - loc1.Y;

            var loc2 = transform(positions[2].Item1, positions[2].Item2);
            var loc3 = transform(positions[3].Item1, positions[3].Item2);

            if((loc2.X + dx, loc2.Y + dy) == ID2
                && (loc3.X + dx, loc3.Y + dy) == ID3)
            {
                var loc2026 = transform(positions[2026].Item1, positions[2026].Item2);
                Console.WriteLine((loc2026.X + dx, loc2026.Y + dy));
            }
        }

    }

    public static void Solve()
    {
        Solve1();
        Solve2();
    }

}