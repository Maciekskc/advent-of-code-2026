namespace Shared;

public class FileReader
{
    public string[] ReadLines(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Plik nie istnieje: {filePath}");

        return File.ReadAllLines(filePath);
    }
}