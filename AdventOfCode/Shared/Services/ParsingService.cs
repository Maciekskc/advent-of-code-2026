using Shared.Interfaces;
using Shared.Types;

namespace Shared.Services;

public class ParsingService
{
    private readonly FileReader _reader;
    private readonly IParserFactory _factory;

    public ParsingService(FileReader reader, IParserFactory factory)
    {
        _reader = reader;
        _factory = factory;
    }

    public object Parse(string filePath, FileType type)
    {
        var lines = _reader.ReadLines(filePath);
        var parser = _factory.Create(type);
        return parser.Parse(lines);
    }
}