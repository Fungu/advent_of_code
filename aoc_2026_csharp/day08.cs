#:package System.Diagnostics.*;

using System.Diagnostics;
using System.Text.RegularExpressions;


string[] input = File.ReadAllLines("C:/Dropbox/advent_of_code/2026/day08.txt");
var stopwatch = Stopwatch.StartNew();
(var part1, var part2) = Solve(input);
stopwatch.Stop();
Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms");
Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");


(string, string) Solve(string[] lines)
{
    string seed = lines[0].Split(": ")[1];
    int start = int.Parse(lines[1].Split(": ")[1]) - 1;
    int length = int.Parse(lines[2].Split(": ")[1]);

    string part1 = "";
    for (int i = start; i < start + length; i++)
    {
        part1 += FindCharAtIndex(seed, i);
    }

    string part2 = "";
    long startPart2 = start + 100_000_000_000_000;
    for (long i = startPart2; i < startPart2 + length; i++)
    {
        part2 += FindCharAtIndex(seed, i);
    }
    
    return (part1, part2);
}

char FindCharAtIndex(string seed, long charIndex)
{
    var indexAfterSeed = charIndex - seed.Length + 1;
    
    var triangleNumberIndex = (long)Math.Ceiling((Math.Sqrt(8 * indexAfterSeed + 1) - 1) / 2);
    var triangleNumber = triangleNumberIndex * (triangleNumberIndex + 1) / 2;

    long seedIndex = triangleNumberIndex + triangleNumber - indexAfterSeed - 1;
    if (seedIndex >= seed.Length)
    {
        return FindCharAtIndex(seed, seedIndex);
    }
    else
    {
        return seed[(int)seedIndex];
    }
}
