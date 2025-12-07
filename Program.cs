var isSample = true;
var lines = File.ReadAllLines(isSample ? "sample.txt" : "input.txt");

Part1(lines, isSample);
Part2(lines, isSample);

static void Part1(string[] lines, bool isSample)
{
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

    for (int i = 1; i < lines.Length; i+=1)
    {
        foreach(var splitter in splitters)
        {
            for(int j = i; j < lines.Length; j++)
            {
                if (lines[j][splitter] == '^')
                {
                    counter++;
                    Console.WriteLine($"splitter at {j} {splitter}");
                    //splitters.Remove(splitter);
                    nextSplitters.AddRange([splitter - 1, splitter + 1]);
                    break;
                }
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