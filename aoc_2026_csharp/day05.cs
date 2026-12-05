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
    var buttons = input.Split(' ').Select(a => new Button(a[1..^1])).ToList();
    
    int part1 = FindSumOfReachableNumbers(buttons, 3, null);
    int part2 = FindSumOfReachableNumbers(buttons, null, 9999);

    return (part1, part2);
}

int FindSumOfReachableNumbers(List<Button> buttons, int? maxPresses, int? maxValue)
{
    int ret = 0;
    HashSet<int> closedSet = [];
    Queue<(int, int)> openQueue = new([(0, 0)]);
    while (openQueue.Count > 0)
    {
        (int value, int presses) = openQueue.Dequeue();
        
        if (closedSet.Contains(value)) continue;
        if (maxPresses != null && presses > maxPresses) continue;
        if (maxValue != null && value > maxValue) continue;
        
        closedSet.Add(value);
        ret += value;
        foreach (var button in buttons)
        {
            int nextValue = button.PressButton(value);
            openQueue.Enqueue((nextValue, presses + 1));
        }
    }

    return ret;
}

class Button
{
    enum ButtonFunction
    {
        Bksp,
        Oct,
        Replace,
        Divide,
        Multiply,
        Append
    }
    
    readonly ButtonFunction function;
    readonly int[] arguments;

    public Button(string buttonString)
    {
        if (buttonString.Equals("bksp"))
        {
            function = ButtonFunction.Bksp;
            arguments = [];
        }
        else if (buttonString.Equals("oct"))
        {
            function = ButtonFunction.Oct;
            arguments = [];
        }
        else if (buttonString.Contains("->"))
        {
            function = ButtonFunction.Replace;
            arguments = buttonString.Split("->").Select(s => int.Parse(s)).ToArray();;
        }
        else if (buttonString[0] == '/')
        {
            function = ButtonFunction.Divide;
            arguments = [int.Parse(buttonString[1..])];
        }
        else if (buttonString[0] == '*')
        {
            function = ButtonFunction.Multiply;
            arguments = [int.Parse(buttonString[1..])];
        }
        else
        {
            function = ButtonFunction.Append;
            arguments = [int.Parse(buttonString)];
        }
    }

    public int PressButton(int value)
    {
        return function switch
        {
            ButtonFunction.Bksp => (int)Math.Floor((double)value / 10),
            ButtonFunction.Oct => int.Parse(Convert.ToString(value, 8)),
            ButtonFunction.Replace => int.Parse(value.ToString().Replace(arguments[0].ToString(), arguments[1].ToString())),
            ButtonFunction.Divide => (int)Math.Floor((double)value / arguments[0]),
            ButtonFunction.Multiply => value * arguments[0],
            ButtonFunction.Append => value * 10 + arguments[0],
            _ => throw new Exception($"Unknown button function: {function}"),
        };
    }
}
