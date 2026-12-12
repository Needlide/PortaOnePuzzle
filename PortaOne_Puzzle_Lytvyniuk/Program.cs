using PortaOne_Puzzle_Lytvyniuk;

var filePath = Path.Combine(Environment.CurrentDirectory, "Input/source.txt");
var sequence = FileReader.ReadFile(filePath);

if (sequence.Length == 0)
{
    return;
}

SequenceNormalizer sequenceNormalizer = new(sequence.Split(['\n', ',', ' ']));
var normalizedSequence = sequenceNormalizer.Normalize();

var indexedSequence = IndexBuilder.BuildIndex(normalizedSequence);

PuzzleSolver solver = new(indexedSequence);
var solvedPuzzle = solver.FindLongest();

foreach (var line in solvedPuzzle)
{
    Console.WriteLine(line);
}