#:package System.Diagnostics.*;

using System.Diagnostics;


string[] input = File.ReadAllLines("C:/Dropbox/advent_of_code/2026/day10.txt");
var stopwatch = Stopwatch.StartNew();
(var part1, var part2) = Solve(input);
stopwatch.Stop();
Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms");
Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");


(long, long) Solve(string[] lines)
{
    long part1 = 1;
    long part2 = 1;
    List<string> section = [];
    for (int i = 0; i < lines.Length; i++)
    {
        string line = lines[i];
        if (i == lines.Length - 1)
        {
            section.Add(line);
            line = "";
        }
        if (line.Equals(""))
        {
            var width = section[0].Length;
            var height = section.Count;
            char[,] grid = new char[height, width];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    grid[y, x] = section[y][x];
                }
            }
            section.Clear();
            part1 *= FindShelter(grid, width, height);
            part2 *= FindShelterBroadcast(grid, width, height);
        }
        else
        {
            section.Add(line);
        }
    }

    return (part1, part2);
}

List<(int x, int y)> FindRobots(char[,] grid, int width, int height, char c = '@')
{
    List<(int x, int y)> ret = [];
    for (int y = 0; y < height; y++)
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[y, x] == c)
            {
                ret.Add((x, y));
            }
        }
    }
    return ret;
}

int FindShelter(char[,] grid, int width, int height)
{
    (int dx, int dy)[] directions = [(1, 0), (-1, 0), (0, 1), (0, -1)];
    
    int totalSteps = 0;
    var robots = FindRobots(grid, width, height);
    foreach (var robot in robots)
    {
        Queue<(int x, int y, int steps)> openQueue = [];
        HashSet<(int x, int y)> closedSet = [];
        openQueue.Enqueue((robot.x, robot.y, 0));
        while (openQueue.Count > 0)
        {
            (int x, int y, int steps) = openQueue.Dequeue();
            closedSet.Add((x, y));
            if (grid[y, x] == 'S')
            {
                totalSteps += steps;
                break;
            }
            foreach ((int dx, int dy) in directions)
            {
                if (grid[y + dy, x + dx] != '#' && !closedSet.Contains((x + dx, y + dy)))
                {
                    openQueue.Enqueue((x + dx, y + dy, steps + 1));
                }
            }
        }
    }
    return totalSteps;
}

int FindShelterBroadcast(char[,] grid, int width, int height)
{
    (int dx, int dy)[] directions = [(1, 0), (-1, 0), (0, 1), (0, -1)];
    
    var openQueue = new PriorityQueue<((int x, int y)[], int steps, int cost), int>();
    var closedDict = new Dictionary<string, int>();
    var startRobots = FindRobots(grid, width, height).ToArray();
    var shelters = FindRobots(grid, width, height, 'S');
    var costGrid = CalculateCostGrid(grid, width, height);
    var startCost = CalculateCosts(startRobots, costGrid);
    openQueue.Enqueue((startRobots, 0, startCost), startCost);
    closedDict.Add(string.Join("#", startRobots.Select(a => $"{a.x}:{a.y}")), startCost);
    while (openQueue.Count > 0)
    {
        (var robots, int steps, int cost) = openQueue.Dequeue();
        
        if (robots.All(a => grid[a.y, a.x] == 'S'))
        {
            return steps;
        }

        foreach ((int dx, int dy) in directions)
        {
            var newRobots = new (int x, int y)[robots.Length];
            robots.CopyTo(newRobots);
            for (int i = 0; i < newRobots.Length; i++)
            {
                if (grid[newRobots[i].y + dy, newRobots[i].x + dx] != '#')
                {
                    newRobots[i].x += dx;
                    newRobots[i].y += dy;
                }
            }
            
            int newCost = (steps + 1) * robots.Length + CalculateCosts(newRobots, costGrid);
            var key = string.Join("#", newRobots.Select(a => $"{a.x}:{a.y}"));
            if (closedDict.TryGetValue(key, out int value) && newCost >= value)
            {
                continue;
            }
            if (!closedDict.TryAdd(key, newCost))
            {
                closedDict[key] = newCost;
            }

            openQueue.Enqueue((newRobots, steps + 1, newCost), newCost);
        }
    }
    throw new Exception("Did not find path");
}

int[,] CalculateCostGrid(char[,] grid, int width, int height)
{
    (int dx, int dy)[] directions = [(1, 0), (-1, 0), (0, 1), (0, -1)];
    int[,] costs = new int[height, width];
    var shelters = FindRobots(grid, width, height, 'S');
    Queue<(int x, int y, int steps)> openQueue = [];
    foreach (var shelter in shelters)
    {
        openQueue.Enqueue((shelter.x, shelter.y, 0));
    }

    while (openQueue.Count > 0)
    {
        (int x, int y, int steps) = openQueue.Dequeue();

        if (costs[y, x] != 0)
        {
            continue;
        }
        costs[y, x] = steps;
        
        foreach ((int dx, int dy) in directions)
        {
            if (grid[y + dy, x + dx] != '#')
            {
                openQueue.Enqueue((x + dx, y + dy, steps + 1));
            }
        }
    }
    return costs;
}

int CalculateCosts((int x, int y)[] robots, int[,] costs)
{
    int ret = 0;
    for (int i = 0; i < robots.Length; i++)
    {
        ret += costs[robots[i].y, robots[i].x];
    }
    return ret;
}
