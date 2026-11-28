using MeowDoku.Data;

namespace MeowDoku.Logic;

public class Analyzer
{
    public static Analysis Check(Puzzle puzzle)
    {
        var results = new Analysis(puzzle);
        foreach (var cat in puzzle.Cats)
        {
            
            // Mark the row as crossed out
        }

        throw new NotImplementedException();
    }
}