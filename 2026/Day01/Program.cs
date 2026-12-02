using System.Collections.Immutable;

async Task<List<int>> ReadFile(string fileName)
{
    return [.. (await File.ReadAllLinesAsync(fileName)).Select(int.Parse)];
}


var input = await ReadFile("input.txt");

var sortedNumbers = input
    .GroupBy(x => x)
    .ToDictionary(group => group.Key, group => group.Count())
    .OrderByDescending(n => n.Value)
    .Select(n => n.Key).ToList();

// Part 1 - 41573070
var result1 = sortedNumbers.Take(3).Aggregate((x, y) => x * y); 
Console.WriteLine("Part 1: {0}", result1);

// Part 2 - 171338496
var result2 = sortedNumbers.TakeLast(3).Aggregate((x, y) => x * y);
Console.WriteLine("Part 2: {0}", result2);
