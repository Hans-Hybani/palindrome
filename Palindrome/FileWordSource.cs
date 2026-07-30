public class FileWordSource
{
    // This class is responsible for reading words from a text file.
    // If the input source changes in the future (for example a SQL database),
    // only this class would need to be replaced.
    public IEnumerable<string> GetWords(string filePath)
    {
        return File.ReadLines(filePath);
    }
}