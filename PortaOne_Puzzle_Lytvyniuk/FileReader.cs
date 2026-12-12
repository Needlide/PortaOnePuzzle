namespace PortaOne_Puzzle_Lytvyniuk;

public static class FileReader
{
    public static string ReadFile(string path)
    {
        try
        {
            return File.ReadAllText(path);
        }
        catch (IOException e)
        {
            Console.WriteLine($"The file could not be read: {path}");
            Console.WriteLine(e.Message);
            throw;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            throw;
        }
    }
}