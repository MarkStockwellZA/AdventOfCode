var isSample = false;
var lines = File.ReadAllLines(isSample ? "sample.txt" : "input.txt");

Part1(lines);
Part2(lines);

static void Part1(string[] lines)
{
   long invalidCount = 0;

   foreach (var line in lines)
   {
       var first = line.Split("-")[0];
       var last = line.Split("-")[1];

       for (var i = long.Parse(first); i <= long.Parse(last); i++)
       {
           var leftHalf = i.ToString()[..(i.ToString().Length / 2)];
           var rightHalf = i.ToString()[(i.ToString().Length / 2)..];
           if (leftHalf == rightHalf)
           {
               //Console.WriteLine($"{i} invalid");
               invalidCount += i;
               continue;
           }
       }
   }

   Console.WriteLine($"Part 1: {invalidCount}");
}

static void Part2(string[] lines)
{
   long invalidCount = 0;

   foreach (var line in lines)
   {
       var first = line.Split("-")[0];
       var last = line.Split("-")[1];

       for (var i = long.Parse(first); i <= long.Parse(last); i++)
       {
           var length = i.ToString().Length;

           if (length % 2 == 0)
           {
               if (i.ToString()[..(length / 2)] == i.ToString()[(length / 2)..])
               {
                   //Console.WriteLine($"{i} invalid");
                   invalidCount += i;
                   continue;
               }
           }

           var a = i.ToString().ToCharArray().Chunk(3).Select(c => new string(c));

           if (length % 3 == 0)
           {
               if (i.ToString()[..(length / 3)] ==
                  i.ToString().Substring(length / 3, length / 3) &&
                  i.ToString()[..(length / 3)] ==
                  i.ToString().Substring(2 * length / 3, length / 3))
               {
                   invalidCount += i;
                   continue;
               }
           }

           if (length % 5 == 0)
           {
               if (i.ToString()[..(length / 5)] ==
                  i.ToString().Substring(length / 5, length / 5) &&
                  i.ToString()[..(length / 5)] ==
                  i.ToString().Substring(2 * length / 5, length / 5) &&
                  i.ToString()[..(length / 5)] ==
                  i.ToString().Substring(3 * length / 5, length / 5) &&
                  i.ToString()[..(length / 5)] ==
                  i.ToString().Substring(4 * length / 5, length / 5))
               {
                   invalidCount += i;
                   continue;
               }
           }

           if (length % 7 == 0)
           {
               if (i.ToString()[..(length / 7)] ==
                   i.ToString().Substring(length / 7, length / 7) &&
                   i.ToString()[..(length / 7)] ==
                   i.ToString().Substring(2 * length / 7, length / 7) &&
                   i.ToString()[..(length / 7)] ==
                   i.ToString().Substring(3 * length / 7, length / 7) &&
                   i.ToString()[..(length / 7)] ==
                   i.ToString().Substring(4 * length / 7, length / 7) &&
                   i.ToString()[..(length / 7)] ==
                   i.ToString().Substring(5 * length / 7, length / 7) &&
                   i.ToString()[..(length / 7)] ==
                   i.ToString().Substring(6 * length / 7, length / 7))
               {
                   invalidCount += i;
                   continue;
               }
           }
       }
   }

   Console.WriteLine($"Part 2: {invalidCount}");
}