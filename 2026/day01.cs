var values = File.ReadAllLines("day01.txt")
    .Select(int.Parse)
    .GroupBy(x => x)
    .ToDictionary(g => g.Key, g => g.Count());

int part1 = values
    .OrderByDescending(kv => kv.Value)
    .Select(kv => kv.Key)
    .Take(3)
    .Aggregate(1, (acc, x) => acc * x);

int part2 = values
    .OrderBy(kv => kv.Value)
    .Select(kv => kv.Key)
    .Take(3)
    .Aggregate(1, (acc, x) => acc * x);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");