int Distance(char from, char to)
{
    const string order = "roygbvroygbv";
    var startIndex = order.IndexOf(from);
    var endIndex = order.IndexOf(to, startIndex + 1);
    return endIndex - startIndex;
}

var input = File.ReadAllText("input.txt");

// Part 1 - 3895
var start = 'r';
var result1 = 0;
foreach (var c in input)
{
    var distance = Distance(start, c);
    // Console.WriteLine("{0} -> {1}: {2}", start, c, distance);
    result1 += distance;
    start = c;
}

Console.WriteLine("Part 1: {0}", result1);

// Part 2 - 6337
char? GetNextBestMove(char c, Dictionary<char, int> remainingCounts)
{
    const string order = "vbgyorvbgyor";
    var index = order.IndexOf(c);
    while (index < order.Length)
    {
        var bestMove = order[index];
        if (remainingCounts.TryGetValue(bestMove, out var count) && count > 0)
        {
            return bestMove;
        }

        index++;
    }

    return null;
}

start = 'r';
var result2 = 0;
var countMap = input.GroupBy(c => c).ToDictionary(k => k.Key, v => v.Count());
for (var i = 0; i < input.Length; i++)
{
    var bestMove = GetNextBestMove(start, countMap);
    if (bestMove == null)
    {
        break;
    }

    result2 += Distance(start, bestMove.Value);
    start = bestMove.Value;
    countMap[bestMove.Value]--;
}

Console.WriteLine("Part 2: {0}", result2);
