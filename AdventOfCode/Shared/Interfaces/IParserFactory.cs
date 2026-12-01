using Shared.Types;

namespace Shared.Interfaces;

public interface  IParserFactory
{
    IParser Create(FileType type);
}