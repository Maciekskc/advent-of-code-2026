using Shared.Interfaces;
using Shared.Types;

namespace Shared.Parsers;

public class ParserFactory : IParserFactory
{
    public IParser Create(FileType type)
    {
        return type switch
        {
            FileType.List   => new ListParser(),
            FileType.String => new StringParser(),
            _ => throw new NotSupportedException($"Unsupported type: {type}")
        };
    }
}