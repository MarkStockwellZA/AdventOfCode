var isSample = false;
var lines = File.ReadAllLines(isSample ? "sample.txt" : "input.txt");

Part1(lines, isSample);
Part2(lines, isSample);

static void Part1(string[] lines, bool isSample)
{
    long total = 0;

    var grp = lines.Select(x => 
        x.Split(' ')
        .Where(x => !string.IsNullOrEmpty(x))
        .ToArray()
    ).ToArray();

    for (long i = 0; i < (isSample ? 4 : 1000); i++)
    {
        total += grp[4][i] == "+"
            ? grp.Sum(x => x[i] == "+" ? 0 : long.Parse(x[i]))
            : grp.Select(x => x[i] == "*" ? 1 : long.Parse(x[i])).Aggregate((x, y) => x * y);
    }

    Console.WriteLine(total);
}

static void Part2(string[] lines, bool isSample)
{
    var prog = lines[0].Length - 1;
    long total = 0;
    List<long> numbers = [];

    while (prog >= 0)
    {
        var n = lines.Select(x => x[prog]).ToArray();

        if (n.All(x => x == ' '))
        {
            numbers = [];
            prog--;
            continue;
        }

        numbers.Add(int.Parse(new string(n)[..(n.Length - 1)]));
        total += n[4] == '+' ? numbers.Sum() : n[4] == '*' ? numbers.Aggregate((x, y) => x * y) : 0;
        prog--;
    }

    Console.WriteLine(total);
}