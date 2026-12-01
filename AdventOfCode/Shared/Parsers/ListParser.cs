using Shared.Interfaces;

namespace Shared.Parsers;

public class ListParser : IParser
{
    public object Parse(string[] lines)
        => lines.Select(int.Parse).ToList();
}