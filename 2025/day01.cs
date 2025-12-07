var lines = File.ReadAllLines("day01.txt");

Part1(lines);
Part2(lines);

static void Part1(string[] lines)
{
    int count = 0;
    int pos = 50;

    foreach (var line in lines)
    {
        pos = (pos + (line[0] == 'L' ? (-int.Parse(line[1..])) : int.Parse(line[1..]))) % 100;
        count = (pos < 0 ? pos + 100 : pos) == 0 ? count + 1 : count;
    }

    Console.WriteLine(count);
}

static void Part2(string[] lines)
{
    int count = 0;
    int pos = 50;

    foreach (var line in lines)
    {
        int num = int.Parse(line[1..]);
        var increment = line[0] == 'L' ? -1 : 1;

        while (num > 0)
        {
            num--;
            pos = (pos + increment) % 100;

            if (pos == 0) count++;
            if (pos < 0) pos += 100;
        }
    }

    Console.WriteLine(count);
}