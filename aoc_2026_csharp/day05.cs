#:package System.Diagnostics.*;

using System.Diagnostics;


string input = File.ReadAllText("C:/Dropbox/advent_of_code/2026/day05.txt");
var stopwatch = Stopwatch.StartNew();
(var part1, var part2) = Solve(input);
stopwatch.Stop();
Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms");
Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");


(int, int) Solve(string input)
{
    int part1 = 0;
    int part2 = 0;

    List<string> buttons = input.Split(' ').Select(s => s[1..^1]).ToList();
    part1 = FindReachableNumbers(buttons, 3, null).Sum();

    part2 = FindReachableNumbers(buttons, null, 9999).Sum();

    return (part1, part2);
}

List<int> FindReachableNumbers(List<string> buttons, int? maxPresses, int? maxValue)
{
    HashSet<int> ret = [];
    Queue<(int, int)> openSet = new([(0, 0)]);
    while (openSet.Count > 0)
    {
        (int value, int presses) = openSet.Dequeue();
        
        if (ret.Contains(value)) continue;
        if (maxPresses != null && presses > maxPresses) continue;
        if (maxValue != null && value > maxValue) continue;
        
        ret.Add(value);
        foreach (var button in buttons)
        {
            int nextValue = PressButton(value, button);
            openSet.Enqueue((nextValue, presses + 1));
        }
    }

    return ret.ToList();
}

int PressButton(int value, string button)
{
    if (button.Equals("bksp"))
    {
        return (int)Math.Floor((double)value / 10);
    }
    else if (button.Equals("oct"))
    {
        return int.Parse(Convert.ToString(value, 8));
    }
    else if (button.Contains("->"))
    {
        string[] arguments = button.Split("->");
        string valueString = value.ToString().Replace(arguments[0], arguments[1]);
        return int.Parse(valueString);
    }
    else if (button[0] == '/')
    {
        return (int)Math.Floor((double)value / int.Parse(button[1..]));
    }
    else if (button[0] == '*')
    {
        return value * int.Parse(button[1..]);
    }
    else
    {
        return value * 10 + int.Parse(button);
    }
}
