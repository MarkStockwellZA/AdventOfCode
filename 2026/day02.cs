var lines = File.ReadAllLines("day02.txt");

var path = "roygbvroygbv";
var steps = lines[0].ToCharArray();

Part1();
Part2();

void Part1()
{
    int position = 1;
    int stepsTaken = 0;
    for(int i=0; i < steps.Length; i++)
    {
        var step = steps[i];
        if(path[position] == step)
        {
            position++;
            stepsTaken++;
        }

        while (path[position] != step)
        {
            if (path[position] == step) continue;

            position++;
            stepsTaken++;
        }

        position %= 6;
    }

    Console.WriteLine($"Part 1: {stepsTaken+1}");
}

void Part2()
{
    //My input was missing 1 letter so the answer might need to be adjusted based on number of missing letters
    var offSet = -5; //skip 1 for every transition
    Console.WriteLine($"Part 2: {steps.Length * 6 + offSet}");
}