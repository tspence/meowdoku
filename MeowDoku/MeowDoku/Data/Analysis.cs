namespace MeowDoku.Data;

public class Analysis(Puzzle source)
{
    /// <summary>
    /// True if the puzzle makes sense; false if the puzzle has a contradiction
    /// </summary>
    public bool Success { get; private set; } = true;

    /// <summary>
    /// The contradiction reason for the puzzle
    /// </summary>
    public string? Contradiction { get; private set; }
    
    /// <summary>
    /// The puzzle that was analyzed.
    /// </summary>
    public Puzzle Source { get; } = source;

    /// <summary>
    /// True or false whether each cell is ruled out
    /// </summary>
    public bool[,] Cells { get; } = new bool[source.Size, source.Size];

    /// <summary>
    /// Place the cat at the specified position and update the crossed out cells
    /// </summary>
    public bool PlaceCat(int row, int col)
    {
        // Mark the cells for the row and column except for the one with the cat in it
        for (int i = 0; i < Source.Size; i++)
        {
            if (i != col)
            {
                MarkCell(row, i);
            }

            if (i != row)
            {
                MarkCell(i, col);
            }
            
            // Now mark the four corner cells
            MarkCell(row - 1, col - 1);
            MarkCell(row + 1, col - 1);
            MarkCell(row - 1, col + 1);
            MarkCell(row + 1, col + 1);
        }
        
        // Finally, mark all cells with the specified color
        var catColor = Source.GetColor(row, col);
        MarkAllColors(catColor);
        return Success;
    }

    private void MarkAllColors(char catColor)
    {
        for (int row = 0; row < Source.Size; row++)
        {
            for (int col = 0; col < Source.Size; col++)
            {
                if (Source.GetColor(row, col) == catColor)
                {
                    MarkCell(row, col);
                }
            }
        }
    }

    private bool MarkCell(int row, int col)
    {
        // Ignore out of bounds issues, we don't care about those
        if (row < 0 || row >= Source.Size || col < 0 || col >= Source.Size)
        {
            return true;
        }
        
        // Is this cell already blocked?
        if (Cells[row, col])
        {
            return false;
        }
        Cells[row, col] = true;
        return true;
    }
}