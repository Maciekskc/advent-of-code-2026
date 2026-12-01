using Shared;
using Shared.Parsers;
using Shared.Services;
using Shared.Types;

var input = (List<int>)new ParsingService(new FileReader(), new ParserFactory()).Parse("input.txt", FileType.List);
if (input is null) return;

var counterDictionary = new Dictionary<int, int>();
foreach (var element in input.Where(element => !counterDictionary.TryAdd(element, 1)))
    counterDictionary[element]++;

Console.WriteLine("""
                  =========================
                        Day 1 - Part1
                  =========================
                  """);

var answerDay1 = counterDictionary
    .OrderByDescending(x => x.Value)
    .Take(3)
    .Select(x => x.Key)
    .Aggregate((x, y) => x * y);
Console.WriteLine($"The answer is {answerDay1}");

Console.WriteLine("""
                  =========================
                        Day 1 - Part2
                  =========================
                  """);

var answerDay2 = counterDictionary
    .OrderBy(x => x.Value)
    .Take(3)
    .Select(x => x.Key)
    .Aggregate((x, y) => x * y);
Console.WriteLine($"The answer is {answerDay2}");