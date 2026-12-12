namespace PortaOne_Puzzle_Lytvyniuk;

public class SequenceNormalizer(IEnumerable<string> sequence)
{
    public List<Entry> Normalize()
    {
        return
        [
            .. from raw in sequence
            where !string.IsNullOrWhiteSpace(raw)
            select raw.Trim()
            into s
            where s.Length >= 4
            select new Entry(s)
        ];
    }
}