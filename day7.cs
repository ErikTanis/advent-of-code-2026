namespace AdventOfCode2026;

public class day7
{
    private static string[] GetDependencies(string[] instruction)
    {
        return instruction[2] switch
        {
            "at" => [],
            "between" => [instruction[3], instruction[5]],
            _ => [instruction[4]],
        };

    }

    private static (int, int) ExecuteInstruction(string[] instruction, Dictionary<string, (int, int)> locations)
    {
        switch (instruction[2])
        {
            case "at":
                int[] coords = [.. instruction[3].Split(',').Select(int.Parse)];
                return (coords[0], coords[1]);
            case "between":
                var a = locations[instruction[3]];
                var b = locations[instruction[5]];
                return ((a.Item1 + b.Item1) / 2, (a.Item2 + b.Item2) / 2);
            default:
                int[] offset = [.. instruction[2].Split(',').Select(int.Parse)];
                var target = locations[instruction[4]];
                return (target.Item1 + offset[0], target.Item2 + offset[1]);
        }
    }

    private static void Solve1()
    {
        string[] lines = File.ReadAllLines("input/input_day7.txt");
        Dictionary<string, (int, int)> locations = [];
        Dictionary<string, string[]> unresolved = [];

        foreach (string line in lines)
        {
            string[] instruction = line.Split(' ');
            string[] dependencies = GetDependencies(instruction);
            if (dependencies.All(locations.ContainsKey))
            {
                locations[instruction[0]] = ExecuteInstruction(instruction, locations);
            }
            else
            {
                unresolved[instruction[0]] = instruction;
            }
        }

        Queue<string> needToKnow = new(["SHOVEL"]);
        HashSet<string> pending = ["SHOVEL"];

        while (needToKnow.TryDequeue(out string? target))
        {
            pending.Remove(target);
            if (locations.ContainsKey(target)) continue;

            string[] instruction = unresolved[target];
            string[] dependencies = GetDependencies(instruction);
            string[] missing = [..dependencies.Where(d => !locations.ContainsKey(d))];

            if (missing.Length == 0)
            {
                locations[target] = ExecuteInstruction(instruction, locations);
                continue;
            }

            foreach (string dependency in missing)
            {
                if (pending.Add(dependency)) needToKnow.Enqueue(dependency);
            }

            if (pending.Add(target)) needToKnow.Enqueue(target);
        }

        Console.WriteLine(locations["SHOVEL"]);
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
