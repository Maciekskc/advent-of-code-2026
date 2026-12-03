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