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

    private static long RevertN(long index, int seedLength)
    {
        long need = index - seedLength;
        long n = (long) Math.Ceiling((Math.Sqrt(8.0 * need + 1) - 1) / 2);
        // fix rounding        
        while (n * (n + 1) / 2 < need) n++;
        while (n > 0 && (n - 1) * n / 2 >= need) n--;

        long totalLength = seedLength + n * (n + 1) / 2;
        return n + totalLength - index;
    }

    private static void Solve2()
    {
        string[] lines = File.ReadAllLines("input/input_day8.txt");
        string seed = lines[0].Split(": ")[1];
        long startIndex = long.Parse(lines[1].Split(": ")[1]) + 100000000000000;
        int length = int.Parse(lines[2].Split(": ")[1]);

        string password = "";

        for(int i = 0; i < length; i++)
        {
            long curr = startIndex + i;
            while(curr > seed.Length) curr = RevertN(curr, seed.Length);
            password += seed[(int)curr-1];
        }

        Console.WriteLine(password);
    }

    public static void Solve()
    {
        Solve1();
        Solve2();
    }

}
