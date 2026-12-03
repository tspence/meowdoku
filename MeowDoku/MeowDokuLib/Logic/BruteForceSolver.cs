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
    public static Solution? SolvePuzzle(Puzzle puzzle)
    {
        var analysis = Analysis.ScanPuzzle(puzzle, false);
        return TryPlaceCatInRow(analysis, 0);
    }
    
    private static Solution? TryPlaceCatInRow(Analysis analysis, int row)
    {
        // If there's a cat in this row already, skip it and just go on to the next one
        if (analysis.PlacedCats.Any(c => c.Row == row))
        {
            if (row == analysis.Source.Size - 1)
            {
                return new Solution()
                {
                    Source = analysis.Source,
                    Cats = analysis.PlacedCats,
                };
            }

            // Okay, check if placing a cat here works. If it does, that's our answer
            return TryPlaceCatInRow(analysis, row + 1);
        }
        
        // Go through all columns in this row and see if we can place a cat there
        for (int col = 0; col < analysis.Source.Size; col++)
        {
            // If the cell is empty, try placing a cat there
            if (!analysis.Cells[row, col])
            {
                // Make a new analysis, place a cat into it, and recurse through remaining rows
                var newAnalysis = analysis.Clone();
                newAnalysis.PlaceCat(row, col);
                if (row == analysis.Source.Size - 1)
                {
                    return new Solution()
                    {
                        Source = newAnalysis.Source,
                        Cats = newAnalysis.PlacedCats,
                    };
                }

                // Okay, check if placing a cat here works. If it does, that's our answer
                var result = TryPlaceCatInRow(newAnalysis, row + 1);
                if (result != null)
                {
                    return result;
                }
            }
        }

        // We couldn't fit this cat
        return null;
    }
}