namespace AdventOfCode2026;

class Program
{
    static void Main(string[] args)
    {
        string dayNum = DateTime.Now.Day.ToString();
        if(args.Length > 0) dayNum = args[0];
        
        switch(dayNum)
        {
            case "1":
                day1.Solve();
                break;
            case "2":
                day2.Solve();
                break;
            case "3":
                day3.Solve();
                break;
            case "4":
                day4.Solve();
                break;
            case "5":
                day5.Solve();
                break;
            case "6":
                day6.Solve();
                break;
            case "7":
                day7.Solve();
                break;
            case "8":
                day8.Solve();
                break;
            case "9":
                day9.Solve();
                break;
            case "10":
                day10.Solve();
                break;
            default:
                Console.WriteLine("Solution not implemented yet.");
                break;
        }
    }
    
}
