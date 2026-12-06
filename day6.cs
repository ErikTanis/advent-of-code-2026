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

    private static void ReconstructGrid()
    {
        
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
        
    }

    public static void Solve()
    {
        Solve1();
        Solve2();
    }

}