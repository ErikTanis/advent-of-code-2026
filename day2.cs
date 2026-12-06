using System.ComponentModel;

namespace AdventOfCode2026;

public class day2
{
    
    private static int GetDistance(char a, char b)
    {
        string pattern = "roygbv";
        if(a == b) return pattern.Length;
        int distance = (pattern.Length - (pattern.IndexOf(a) - pattern.IndexOf(b))) % pattern.Length;
        return distance;
    }

    private static void Solve1()
    {
        char[] instructions = ['r', ..File.ReadAllText("input/input_day2.txt").ToCharArray()];
        var totalDistance = instructions
            .Zip(instructions.Skip(1), GetDistance)
            .Sum();
        Console.WriteLine(totalDistance);
    }

    private static void Solve2()
    {
        List<char> instructions = [..File.ReadAllText("input/input_day2.txt").ToCharArray()];
        List<char> newInstructions = ['r'];
        int count = 0;

        while(instructions.Count > 0)
        {
            char last = newInstructions.Last();
            char next = instructions.MaxBy(x => GetDistance(last, x));
            instructions.Remove(next);
            newInstructions.Add(next);
            count += GetDistance(last, next);
        }        

        Console.WriteLine(count);
    }

    public static void Solve()
    {
        Solve1();
        Solve2();
    }

}