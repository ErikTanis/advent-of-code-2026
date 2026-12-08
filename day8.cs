namespace AdventOfCode2026;

public class day8
{
    
    private static void Solve1()
    {
        string[] lines = File.ReadAllLines("input/input_day8.txt");
        string seed = lines[0].Split(": ")[1];
        int startIndex = int.Parse(lines[1].Split(": ")[1]);
        int length = int.Parse(lines[2].Split(": ")[1]);

        int minLength = startIndex + length;
        
        string extendedSeed = seed;
        int i = 1;
        while(extendedSeed.Length < minLength)
        {
            string addition = new([..extendedSeed.Skip(i - 1).Take(i).Reverse()]);
            extendedSeed += addition;
            i++;
        }
        Console.WriteLine(new string([..extendedSeed.Skip(startIndex - 1).Take(length)]));
    }

    private static void Solve2()
    {
        
    }

    public static void Solve()
    {
        Solve1();
    }

}
