namespace AdventOfCode2026;

public class day9
{
    private record DirectionConnection(bool North, bool East, bool South, bool West);
    
    private static char[,] GetMainboard()
    {
        string[] lines = File.ReadAllLines("input/input_day9.txt");
        char[,] grid = new char[lines.Length, lines.Max(l => l.Length)];
        for(int y = 0; y < lines.Length; y++)
        {
            for(int x = 0; x < lines[y].Length; x++) grid[x, y] = lines[y][x];
        }
        return grid;
    }

    private static void PrintGrid(char[,] grid)
    {
        for(int y = 0; y < grid.GetLength(0); y++)
        {
            for(int x = 0; x < grid.GetLength(1); x++)
            {
                Console.Write(grid[x, y]);
            }
            Console.WriteLine();
        }
    }

    private static char[,] FillGrid(char[,] grid)
    {
        Dictionary<char, DirectionConnection> traces = new()
        {
            { '|', new(true, false, true, false) },
            { '-', new(false, true, false, true) },
            { 'F', new(false, true, true, false) },
            { '7', new(false, false, true, true) },
            { 'L', new(true, true, false, false) },
            { 'J', new(true, false, false, true) },
            { '#', new(false, false, false, false) }
        };
        bool gridChanged = false;

        for(int y = 0; y < grid.GetLength(0); y++)
        {
            for(int x = 0; x < grid.GetLength(1); x++)
            {
                if(grid[x, y] != '.') continue;

                Dictionary<char, DirectionConnection> candidates = new([..traces.Where(t => t.Key != '#')]);
                
                // Filter away all candidates that dont fit north side
                if(y > 0)
                {
                    char north = grid[x, y-1];
                    if(north != '.') candidates = new([..candidates.Where(t => t.Value.North == traces[north].South)]);
                }
                else candidates = new([..candidates.Where(t => t.Value.North == false)]);

                // East side
                if(x < grid.GetLength(1) - 1)
                {
                    char east = grid[x + 1, y];
                    if(east != '.') candidates = new([..candidates.Where(t => t.Value.East == traces[east].West)]);
                }
                else candidates = new([..candidates.Where(t => t.Value.East == false)]);

                // South side
                if(y < grid.GetLength(0) - 1)
                {
                    char south = grid[x, y+1];
                    if(south != '.') candidates = new([..candidates.Where(t => t.Value.South == traces[south].North)]);
                }
                else candidates = new([..candidates.Where(t => t.Value.South == false)]);

                // West side
                if(x > 0)
                {
                    char west = grid[x-1, y];
                    if(west != '.') candidates = new([..candidates.Where(t => t.Value.West == traces[west].East)]);
                }
                else candidates = new([..candidates.Where(t => t.Value.West == false)]);


                if(candidates.Count == 1)
                {
                    grid[x, y] = candidates.First().Key;
                    gridChanged = true;
                }
            }
        }
        if(gridChanged) return FillGrid(grid);
        return grid;
    }

    private static void Solve1()
    {
        char[,] grid = FillGrid(GetMainboard());
        Dictionary<char, int> timeValues = new()
        {
            { '|', 2 },
            { '-', 3 },
            { 'F', 5 },
            { '7', 7 },
            { 'L', 11 },
            { 'J', 13 }
        };

        long totalTime = 0;
        
        for(int y = 0; y < grid.GetLength(0); y++)
        {
            for(int x = 0; x < grid.GetLength(1); x++)
            {
                if(grid[x, y] == '.' || grid[x, y] == '#') continue;
                totalTime += timeValues[grid[x, y]] * (1 + y + (x * 1000));
            }
        }
        Console.WriteLine(totalTime);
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