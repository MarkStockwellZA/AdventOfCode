var isSample = false;
var lines = File.ReadAllLines(isSample ? "sample.txt" : "input.txt");

Part1(lines);
Part2(lines);

static void Part1(string[] lines)
{
    var ranges = new List<(long start, long end)>();
    long count = 0;
    bool processingRanges = true;
    for (long i = 0; i < lines.Length; i++)
    {
        if (lines[i] == "")
        {
            processingRanges = false;
            continue;
        }

        if (processingRanges)
        {
            var parts = lines[i].Split('-').Select(long.Parse).ToArray();
            ranges.Add((parts[0], parts[1]));
            continue;
        }

        var ingredient = long.Parse(lines[i]);

        if(ranges.Any(x => ingredient >= x.start && ingredient <= x.end))
        {
            count++;
        }
    }
    Console.WriteLine(count);
}

static void Part2(string[] lines)
{
    var ranges = new List<(long start, long end)>();
    long count = 0;
    for (long i = 0; i < lines.Length; i++)
    {
        if (lines[i] == "")
        {
            break;
        }

        var parts = lines[i].Split('-').Select(long.Parse).ToArray();
        ranges.Add((parts[0], parts[1]));
    }

    var sortedRanges = ranges.OrderBy(r => r.start).ToArray();

    long currentMax = sortedRanges[0].end;

    for (int i = 0; i < sortedRanges.Length; i++)
    {
        if(i > 0 && sortedRanges[i].start <= currentMax)
        {
            sortedRanges[i].start = currentMax + 1;
        }

        if (sortedRanges[i].start <= sortedRanges[i].end)
        {
            count += sortedRanges[i].end - sortedRanges[i].start + 1;

            if (sortedRanges[i].end > currentMax)
            {
                currentMax = sortedRanges[i].end;
            }
        }
    }

    Console.WriteLine(count);
}