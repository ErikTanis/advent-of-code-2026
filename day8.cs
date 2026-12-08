namespace AdventOfCode2026;

public class day8
{
    
    private static void Solve1()
    {
        string[] lines = File.ReadAllLines("input/input_day8.txt");
        string seed = lines[0].Split(": ")[1];
        long startIndex = long.Parse(lines[1].Split(": ")[1]);
        int length = int.Parse(lines[2].Split(": ")[1]);

        string password = GetPassword(seed, startIndex, length);

        Console.WriteLine(password);
    }

    private static void Solve2()
    {
        string[] lines = File.ReadAllLines("input/input_day8.txt");
        string seed = lines[0].Split(": ")[1];
        long startIndex = long.Parse(lines[1].Split(": ")[1]);
        int length = int.Parse(lines[2].Split(": ")[1]);

        string password = GetPassword(seed, startIndex + 100000000000000, length);

        Console.WriteLine(password);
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

    private static string GetPassword(string seed, long startIndex, int passwordLength)
    {
        string password = "";

        for(int i = 0; i < passwordLength; i++)
        {
            long curr = startIndex + i;
            while(curr > seed.Length) curr = RevertN(curr, seed.Length);
            password += seed[(int)curr-1];
        }

        return password;
    }

    public static void Solve()
    {
        Solve1();
        Solve2();
    }

}
