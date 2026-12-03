using System.Text.Json;
using Shared;
using Shared.Parsers;
using Shared.Services;
using Shared.Types;

var input = (string)new ParsingService(new FileReader(), new ParserFactory()).Parse("input.txt", FileType.String);
if (input is null) return;

var waypoints = new Dictionary<char, int>()
{
    {'r',1},
    {'o',2},
    {'y',3},
    {'g',4},
    {'b',5},
    {'v',6},
};
 
Console.WriteLine("""
                  =========================
                        Day 2 - Part1
                  =========================
                  """);

List<int> indexes = [1];
indexes.AddRange(input.Select(element => waypoints[element]));

var distance = 0;
for (var i = 1; i < indexes.Count; i++)
{
    if (indexes[i - 1] > indexes[i])
    {
        distance += (6 - indexes[i - 1]) + indexes[i];
    }else if(indexes[i - 1] == indexes[i])

    {
        distance += 6;
    }
    else if(indexes[i - 1] < indexes[i])
    {
        distance += indexes[i] - indexes[i - 1];
    }
}
Console.WriteLine($"The answer is {distance}");

Console.WriteLine("""
                  =========================
                        Day 2 - Part2
                  =========================
                  """);
var waypointsPart2 = new Dictionary<char, int>()
{
    {'r',6},
    {'o',1},
    {'y',2},
    {'g',3},
    {'b',4},
    {'v',5},
};

List<int> indexesPart2 = [6];
indexesPart2.AddRange(input.Select(element => waypointsPart2[element]));
indexesPart2.Sort((x,y)=>y.CompareTo(x));
distance = 0;
for (var i = 1; i < indexesPart2.Count; i++)
{
    distance += (6 - indexesPart2[i-1]) + indexesPart2[i];
}
Console.WriteLine($"The answer is {distance}");
