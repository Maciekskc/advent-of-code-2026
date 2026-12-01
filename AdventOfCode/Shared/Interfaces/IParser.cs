namespace Shared.Interfaces;

public interface IParser
{
    object Parse(string[] lines);
}