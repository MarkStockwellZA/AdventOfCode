var isSample = false;
var lines = File.ReadAllLines(isSample ? "sample.txt" : "input.txt");

Part1(lines, isSample);
Part2(lines, isSample);

static void Part1(string[] lines, bool isSample)
{
    List<(int,int)> allSplitters = [];
    long counter = 0;
    List<int> splitters = [];
    List<int> nextSplitters = [];

    for (int i=0; i<lines[0].Length; i++)
    {
        if (lines[0][i]=='S')
        {
            splitters.Add(i);
        }
    }

    for (int i = 1; i < lines.Length; i++)
    {
        foreach(var splitter in splitters)
        {
            if (lines[i][splitter] != '^' || allSplitters.Contains((i, splitter)))
            {
                nextSplitters.Add(splitter);
                continue;
            }

            allSplitters.Add((i, splitter));
            counter++;
            Console.WriteLine($"splitter at {i} {splitter}");

            if (!nextSplitters.Contains(splitter - 1))
            {
                nextSplitters.Add(splitter - 1);
            }

            if (!nextSplitters.Contains(splitter + 1))
            {
                nextSplitters.Add(splitter + 1);
            }
        }
        splitters = [..nextSplitters.Distinct()];
        nextSplitters = [];
    }

    Console.WriteLine(counter);
}

static void Part2(string[] lines, bool isSample)
{

}