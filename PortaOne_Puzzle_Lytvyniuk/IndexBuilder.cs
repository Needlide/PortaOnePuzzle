namespace PortaOne_Puzzle_Lytvyniuk;

public abstract class IndexBuilder()
{
    public static Dictionary<string, List<Entry>> BuildIndex(List<Entry> entries)
    {
        var index = new Dictionary<string, List<Entry>>();

        foreach (var entry in entries)
        {
            if (!index.TryGetValue(entry.FirstPart, out var list))
            {
                list = [];
                index[entry.FirstPart] = list;
            }
            list.Add(entry);
        }

        return index;
    }
}