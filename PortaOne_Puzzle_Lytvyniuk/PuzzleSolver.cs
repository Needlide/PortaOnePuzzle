namespace PortaOne_Puzzle_Lytvyniuk;

public class PuzzleSolver(Dictionary<string, List<Entry>> lookup)
{
    private List<Entry> _bestSequence = [];

    public List<Entry> FindLongest()
    {
        List<Entry> currentSequence = [];
        
        // SelectMany - flatten lists returned by lookup.Values
        foreach (var startEntry in lookup.Values.SelectMany(bucket => bucket))
        {
            startEntry.IsUsed = true;
            currentSequence.Add(startEntry);

            ExpandSequence(startEntry, currentSequence);
                
            currentSequence.RemoveAt(currentSequence.Count - 1);
            startEntry.IsUsed = false;
        }

        return _bestSequence;
    }
    
    private void ExpandSequence(Entry current, List<Entry> currentSequence)
    {
        // If sequence became longer than the saved one - update
        if (currentSequence.Count > _bestSequence.Count)
        {
            _bestSequence = [.. currentSequence];
        }
        
        // Any entries where FirstPart equals to current.SecondPart?
        if (!lookup.TryGetValue(current.SecondPart, out var nextCandidates))
        {
            // No such entries, exiting
            return;
        }

        foreach (var next in nextCandidates.Where(next => !next.IsUsed))
        {
            // We have entry where FirstPart matches the SecondPart of the last entry 
            next.IsUsed = true;
            currentSequence.Add(next);

            // Continue searching for entries where FirstPart matches the SecondPart 
            ExpandSequence(next, currentSequence);
            
            // Remove last entry to try to use another to find if longer sequence is possible
            currentSequence.RemoveAt(currentSequence.Count - 1);
            next.IsUsed = false;
        }
    }
}