var isSample = false;
var lines = File.ReadAllLines(isSample ? "sample.txt" : "input.txt");

Solve(lines, 2);
Solve(lines, 12);

static void Solve(string[] lines, int numberOfDigits)
{
    long result = 0;

    foreach (var line in lines)
    {
        var finalNumber = FirstMax(line, numberOfDigits - 1, out var startIndex);

        for (int i = 0; i < numberOfDigits - 1; i++)
        {
            var (maxSecondCell, maxPosition) = NextBiggest(line, startIndex, numberOfDigits - i - 2);
            finalNumber += $"{maxSecondCell}";
            startIndex = maxPosition;
        }

        var finalValue = long.Parse(finalNumber);
        result += finalValue;
    }

    Console.WriteLine("Answer " + result);
}

static string FirstMax(string line, int offset, out int startIndex)
{
    var maxFirstCell = 0;
    startIndex = 0;
    for (int i = 0; i < line.Length - offset; i++)
    {
        var cellValue = int.Parse(line[i].ToString());
        if (cellValue > maxFirstCell)
        {
            maxFirstCell = cellValue;
            startIndex = i;
        }
        if (maxFirstCell == 9)
        {
            break;
        }
    }

    return maxFirstCell.ToString();
}

static (int, int) NextBiggest(string line, int startIndex, int availablePositions)
{
    var maxSecondCell = 0;
    var maxPosition = 0;
    var searchableLength = line.Length - startIndex - availablePositions;

    for (int i = startIndex + 1; i < startIndex + searchableLength; i++)
    {
        var nextCellValue = int.Parse(line[i].ToString());
        if (nextCellValue > maxSecondCell)
        {
            maxSecondCell = nextCellValue;
            maxPosition = i;
        }
    }

    return (maxSecondCell, maxPosition);
}