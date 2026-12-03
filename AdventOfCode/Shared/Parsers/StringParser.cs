using Shared.Interfaces;

namespace Shared.Parsers;

public class StringParser : IParser
{
    public object Parse(string[] lines)
        => string.Join("", lines);
}