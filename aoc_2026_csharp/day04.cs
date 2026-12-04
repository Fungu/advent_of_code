#:package System.Diagnostics.*;

using System.Diagnostics;


string[] input = File.ReadAllLines("C:/Dropbox/advent_of_code/2026/day04.txt");
var stopwatch = Stopwatch.StartNew();
(var part1, var part2) = Solve(input);
stopwatch.Stop();
Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms");
Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");


(int, int) Solve(string[] lines)
{
    int part1 = 0;
    foreach (var line in lines)
    {
        part1 += FindSmallestInstructionLength(line);
    }
    
    int part2 = FindSmallestInstructionLength(string.Join("", lines));

    return (part1, part2);
}

int FindSmallestInstructionLength(string barcode)
{
    for (int length = 1; length < barcode.Length; length++)
    {
        if (TestInstructionLength(barcode, length))
        {
            return length;
        }
    }
    return barcode.Length;
}

bool TestInstructionLength(string barcode, int length)
{
    for (int i = 0; i < length; i++)
    {
        char sliceChar = '?';
        for (int j = i; j < barcode.Length; j += length)
        {
            if (sliceChar == '?')
            {
                sliceChar = barcode[j];
            }
            else if (barcode[j] != '?' && barcode[j] != sliceChar)
            {
                return false;
            }
        }
    }
    return true;
}
