#:package System.Diagnostics.*;

using System.Diagnostics;


string[] input = File.ReadAllLines("C:/Dropbox/advent_of_code/2026/day06.txt");
var stopwatch = Stopwatch.StartNew();
(var part1, var part2) = Solve(input);
stopwatch.Stop();
Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms");
Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");


(int, string) Solve(string[] lines)
{
    var links = ConstructLinks(lines);

    var width = (int)Math.Sqrt(links.Count);
    Debug.Assert(width * width == links.Count, "The grid must be square");

    var grid = ConstructGrid(links, width);
    int part1 = grid[width / 2, width / 2];

    (int x, int y) target1 = (47, 30);
    (int x, int y) target2 = (29, 59);

    (int x, int y) actual1 = FindCoordinateForId(grid, width, 1);
    (int x, int y) actual2 = FindCoordinateForId(grid, width, 2);
    (int x, int y) actual2026 = FindCoordinateForId(grid, width, 2026);
    
    if (Math.Abs(target1.x - target2.x) != Math.Abs(actual1.x - actual2.x))
    {
        Debug.Assert(Math.Abs(target1.x - target2.x) != Math.Abs(actual1.x - actual2.x), "Light with ID 1 and ID 2 can not be diagonal to each other.");
        actual1 = (actual1.y, actual1.x);
        actual2 = (actual2.y, actual2.x);
        actual2026 = (actual2026.y, actual2026.x);
    }

    if (target1.x - target2.x != actual1.x - actual2.x)
    {
        actual1.x = width - actual1.x - 1;
        actual2.x = width - actual2.x - 1;
        actual2026.x = width - actual2026.x - 1;
    }
    if (target1.y - target2.y != actual1.y - actual2.y)
    {
        actual1.y = width - actual1.y - 1;
        actual2.y = width - actual2.y - 1;
        actual2026.y = width - actual2026.y - 1;
    }

    (int x, int y) offset = (target1.x - actual1.x, target1.y - actual1.y);
    string part2 = $"{actual2026.x + offset.x},{actual2026.y + offset.y}";

    return (part1, part2);
}

Dictionary<int, List<int>> ConstructLinks(string[] lines)
{
    var links = new Dictionary<int, List<int>>();
    foreach (var line in lines)
    {
        var left = int.Parse(line.Split('-')[0]);
        var right = line.Split('-')[1].Split(',').Select(int.Parse).ToList();
        
        if (!links.ContainsKey(left))
        {
            links.Add(left, right);
        }
        else
        {
            links[left].AddRange(right);
        }
        foreach (var r in right)
        {
            if (!links.ContainsKey(r))
            {
                links.Add(r, [left]);
            }
            else
            {
                links[r].Add(left);
            }
        }
    }
    return links;
}

int[,] ConstructGrid(Dictionary<int, List<int>> links, int width)
{
    int[,] grid = new int[width, width];
    var corner = links.Keys.First(k => links[k].Count == 2);
    grid[0, 0] = corner;
    grid[1, 0] = links[corner][0];
    grid[0, 1] = links[corner][1];
    for (int i = 2; i < width; i++)
    {
        grid[0, i] = links.Keys.First(k => k != grid[0, i - 2] && links[k].Count <= 3 && links[k].Contains(grid[0, i - 1]));
        grid[i, 0] = links.Keys.First(k => k != grid[i - 2, 0] && links[k].Count <= 3 && links[k].Contains(grid[i - 1, 0]));
    }
    for (int y = 1; y < width; y++)
    {
        for (int x = 1; x < width; x++)
        {
            grid[y, x] = links.Keys.First(k => k != grid[y - 1, x - 1] && links[k].Contains(grid[y - 1, x]) && links[k].Contains(grid[y, x - 1]));
        }
    }
    return grid;
}

(int, int) FindCoordinateForId(int[,] grid, int width, int id)
{
    for (int y = 0; y < width; y++)
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[y, x] == id)
            {
                return (x, y);
            }
        }
    }
    throw new Exception($"Grid does not contain id {id}");
}
