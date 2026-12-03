#:package System.Diagnostics.*;

using System.Diagnostics;


string[] input = File.ReadAllLines("C:/Dropbox/advent_of_code/2026/day03.txt");
var stopwatch = Stopwatch.StartNew();
(var part1, var part2) = Solve(input);
stopwatch.Stop();
Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms");
Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");


(int, int) Solve(string[] lines)
{
    
    int part1 = 0;
    for (int y = 0; y < lines.Length; y++)
    {
        for (int x = 0; x < lines[y].Length; x++)
        {
            if (lines[y][x] != '#') continue;
            for (int xx = x + 1; xx < lines[y].Length; xx++)
            {
                int delta = xx - x;
                if (y + delta < lines.Length && 
                    lines[y][x + delta] == '#' && 
                    lines[y + delta][x] == '#' && 
                    lines[y + delta][x + delta] == '#')
                {
                    part1++;
                }
            }
        }
    }

    int part2 = 0;
    for (int y = 0; y < lines.Length; y++)
    {
        for (int x = 0; x < lines[y].Length; x++)
        {
            if (lines[y][x] != '#') continue;
            for (int yy = y + 1; yy < lines.Length; yy++)
            {
                for (int xx = x + 1; xx < lines[y].Length; xx++)
                {
                    if (lines[yy][xx] != '#') 
                        continue;
                    int deltaX = xx - x;
                    int deltaY = yy - y;
                    
                    if (y + deltaX >= lines.Length || y + deltaX < 0 ||
                        x - deltaY >= lines[y].Length || x - deltaY < 0 ||
                        lines[y + deltaX][x - deltaY] != '#')
                        continue;

                    if (yy + deltaX >= lines.Length || yy + deltaX < 0 ||
                        xx - deltaY >= lines[y].Length || xx - deltaY < 0 ||
                        lines[yy + deltaX][xx - deltaY] != '#')
                        continue;
                    
                    part2++;
                }
            }
        }
    }
    part2 += part1;

    return (part1, part2);
}
