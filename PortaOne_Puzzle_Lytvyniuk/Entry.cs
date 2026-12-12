namespace PortaOne_Puzzle_Lytvyniuk;

public class Entry(string original)
{
    public bool IsUsed { get; set; }

    private string Original { get; } = original;
    public string FirstPart { get; } = original[..2];
    public string SecondPart { get; } = original[^2..];

    public override string ToString() => Original;
}