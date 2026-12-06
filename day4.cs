namespace AdventOfCode2026;

public class day4
{

    private static bool PatternFits(string pattern, string instructions)
    {
        char[] letters = pattern.ToCharArray();
        int length = letters.Length;

        // Check if pattern matches
        for(int y = 0; y < instructions.Length; y++)
        {
            char instruction = instructions[y];
            if(instruction == '?') continue;

            int patternSlot = y % length;

            // If ? in pattern: take over letter from instruction
            if(letters[patternSlot] == '?')
            {
                letters[patternSlot] = instruction;
                continue;
            }
            if(letters[patternSlot] != instruction) return false;
        }

        return true;
    }

    private static void Solve1()
    {
        string[] lines = File.ReadAllLines("input/input_day4.txt");

        int count = 0;

        foreach(var line in lines)
        {
            if(line.Replace("?", "").Length == 0)
            {
                count++;
                continue;
            }
            for(int i = 1; i <= line.Length; i++)
            {
                var proposedPattern = new string([..line.ToCharArray().Take(i)]);
                if(PatternFits(proposedPattern, line))
                {
                    count += proposedPattern.Length;
                    break;
                }
            }
        }
        Console.WriteLine(count);
    }

    private static void Solve2()
    {
        string barcode = File.ReadAllText("input/input_day4.txt").Replace("\n", "");

        for(int i = 1; i <= barcode.Length; i++)
        {
            var proposedPattern = new string([..barcode.ToCharArray().Take(i)]);
            if(PatternFits(proposedPattern, barcode))
            {
                Console.WriteLine(proposedPattern.Length);
                break;
            }
        }
    }

    public static void Solve()
    {
        Solve1();
        Solve2();
    }

}