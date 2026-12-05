namespace AdventOfCode2026;

public class day5
{ 
    private static int executeOperation(int curr, string instruction, int max = int.MaxValue)
    {
        string strippedOperation = new([..instruction.Skip(1).SkipLast(1)]);

        string operation = new string([..strippedOperation.Where(c => !char.IsDigit(c))]);

        int ans = curr;

        switch (operation)
        {
            case "oct":
                ans = int.Parse(Convert.ToString(ans, 8));
                break;
            case "bksp":
                ans = (int) Math.Floor((double) ans / 10);
                break;
            case "*":
                ans *= int.Parse(new string([..strippedOperation.Where(char.IsDigit)]));
                break;
            case "/":
                ans /= int.Parse(new string([..strippedOperation.Where(char.IsDigit)]));
                break;
            case "->":
                char from = strippedOperation.First(char.IsDigit);
                char to = strippedOperation.Last(char.IsDigit);
                string replaced = ans.ToString().Replace(from, to);
                ans = int.Parse(replaced);
                break;
            default:
                if(ans == 0) {
                    ans = int.Parse(new string([..strippedOperation.Where(char.IsDigit)]));
                    break;
                }
                ans = int.Parse(ans.ToString() + new string([..strippedOperation.Where(char.IsDigit)]));
                break;
        }
        if(ans > max) return curr;
        return ans;
    }

    private static void Solve1()
    {
        string[] buttons = File.ReadAllLines("input/input_day5.txt")[0].Split(" ");
        
        HashSet<int> numbersReached = new();

        foreach(var b1 in buttons)
        {
            foreach(var b2 in buttons)
            {
                foreach(var b3 in buttons)
                {
                    int o1 = executeOperation(0, b1);
                    numbersReached.Add(o1);

                    int o2 = executeOperation(o1, b2);
                    numbersReached.Add(o2);

                    int o3 = executeOperation(o2, b3);
                    numbersReached.Add(o3);
                }
            }   
        }
        Console.WriteLine(numbersReached.Sum());
    }

    private static void Solve2()
    {
        string[] buttons = File.ReadAllLines("input/input_day5.txt")[0].Split(" ");

        HashSet<int> numbersReached = [0];
        Queue<int> nextNums = new([0]);

        while (nextNums.TryDequeue(out int current))
        {
            foreach (var b in buttons)
            {
                int next = executeOperation(current, b, 9999);
                if (numbersReached.Add(next))
                    nextNums.Enqueue(next);
            }
        }
        Console.WriteLine(numbersReached.Sum());
    }

    public static void Solve()
    {
        Solve1();
        Solve2();
    }
}
