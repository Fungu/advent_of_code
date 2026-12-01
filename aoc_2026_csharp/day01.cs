#:package System.Diagnostics.*;

using System.Diagnostics;


string[] input = File.ReadAllLines("C:/Dropbox/advent_of_code/2026/day01.txt");
var stopwatch = Stopwatch.StartNew();
(var part1, var part2) = Solve(input);
stopwatch.Stop();
Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms");
Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");


(int, int) Solve(string[] lines)
{
    var grouped = lines.Select(int.Parse)
                        .GroupBy(a => a)
                        .OrderByDescending(a => a.Count())
                        .ToList();
    
    int part1 = grouped[0].Key * grouped[1].Key * grouped[2].Key;
    int part2 = grouped[^1].Key * grouped[^2].Key * grouped[^3].Key;

    return (part1, part2);
}
