using MeowDoku.Data;

namespace MeowDoku.Logic;

public class BruteForceSolver
{
    /// <summary>
    /// Solves the puzzle using the traditional eight queens solution pattern:
    /// Keep placing cats until the puzzle fails. 
    /// </summary>
    /// <param name="puzzle"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public static Solution SolvePuzzle(Puzzle puzzle)
    {
        var analysis = Analyzer.Check(puzzle);
        for (int i = 0; i < puzzle.Size; i++)
        {
            // Place a cat in each spot in row 1
            analysis.TryPlaceCat(1, i);
        }
    }

    private static bool TryPlaceCat(Analysis analysis, int i, int i1)
    {
        throw new NotImplementedException();
    }
}