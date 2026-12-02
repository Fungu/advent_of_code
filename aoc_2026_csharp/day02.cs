#:package System.Diagnostics.*;

using System.Diagnostics;


string input = File.ReadAllText("C:/Dropbox/advent_of_code/2026/day02.txt");
var stopwatch = Stopwatch.StartNew();
(var part1, var part2) = Solve(input);
stopwatch.Stop();
Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms");
Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");


(int, int) Solve(string line)
{
    var waypoints = new Dictionary<char, int>
    {
        { 'o', 1 },
        { 'y', 2 },
        { 'g', 3 },
        { 'b', 4 },
        { 'v', 5 },
        { 'r', 6 }
    };
    var program = ('r' + line).Select(a => waypoints[a]).ToList();

    int part1 = RunProgram(program, waypoints.Count);

    program = program.OrderDescending().ToList();
    int part2 = RunProgram(program, waypoints.Count);

    return (part1, part2);
}

int RunProgram(List<int> program, int waypointCount)
{
    int ret = 0;
    for (int i = 1; i < program.Count; i++)
    {
        int delta = program[i] - program[i - 1];
        if (delta <= 0) delta += waypointCount;
        ret += delta;
    }
    return ret;
}
