var isSample = false;
var lines = File.ReadAllLines(isSample ? "sample.txt" : "input.txt").Select(x => x.ToCharArray()).ToArray();

Part1(lines);
Part2(lines);

static void Part1(char[][] lines) => Console.WriteLine(RemoveRolls(lines, false));

static void Part2(char[][] lines)
{
    int total = 0, removed = 0;

    do
    {
        removed = RemoveRolls(lines);
        total += removed;
    } while (removed > 0);

    Console.WriteLine(total);
}

static int RemoveRolls(char[][] lines, bool remove = true)
{
    int canAccess = 0;

    for (int y = 0; y < lines.Length; y++)
    {
        for (int x = 0; x < lines[0].Length; x++)
        {
            if (lines[y][x] == '.')
            {
                continue;
            }

            int count = 0;

            var leftTop = ' ';
            var left = ' ';
            var top = ' ';
            var rightBottom = ' ';
            var right = ' ';
            var bottom = ' ';
            var topRight = ' ';
            var leftBottom = ' ';

            if (x > 0 && y > 0)
            {
                leftTop = lines[y - 1][x - 1];
                left = lines[y][x - 1];
                top = lines[y - 1][x];
            }
            else if (x > 0)
            {
                left = lines[y][x - 1];
            }
            else if (y > 0)
            {
                top = lines[y - 1][x];
            }

            if (x < lines[0].Length - 1 && y < lines[0].Length - 1)
            {
                rightBottom = lines[y + 1][x + 1];
                right = lines[y][x + 1];
                bottom = lines[y + 1][x];
            }
            else if (x < lines[0].Length - 1)
            {
                right = lines[y][x + 1];
            }
            else if (y < lines[0].Length - 1)
            {
                bottom = lines[y + 1][x];
            }

            if (x < lines[0].Length - 1 && y > 0)
            {
                topRight = lines[y - 1][x + 1];
            }

            if (x > 0 && y < lines[0].Length - 1)
            {
                leftBottom = lines[y + 1][x - 1];
            }

            if (leftTop == '@')
            {
                count++;
            }
            if (left == '@')
            {
                count++;
            }
            if (top == '@')
            {
                count++;
            }
            if (rightBottom == '@')
            {
                count++;
            }
            if (right == '@')
            {
                count++;
            }
            if (bottom == '@')
            {
                count++;
            }
            if (topRight == '@')
            {
                count++;
            }
            if (leftBottom == '@')
            {
                count++;
            }

            if (count <= 3)
            {
                canAccess++;
                if (remove)
                {
                    lines[y][x] = '.';
                }
            }
        }
    }

    return canAccess;
}