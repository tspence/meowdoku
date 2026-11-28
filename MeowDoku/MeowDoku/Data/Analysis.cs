using System.Drawing;
using System.Text;

namespace MeowDoku.Data;

public class Analysis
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
    public Puzzle Source { get; private set; }

    /// <summary>
    /// True or false whether each cell is ruled out
    /// </summary>
    public bool[,] Cells { get; private set; } = new bool[0, 0];

    /// <summary>
    /// The list of cats placed within this analysis
    /// </summary>
    public List<Cat> PlacedCats { get; private set; } = new();

    
    /// <summary>
    /// Build a new analysis
    /// </summary>
    public static Analysis ScanPuzzle(Puzzle source)
    {
        var result = new Analysis()
        {
            Source = source,
            Cells = new bool[source.Size, source.Size],
        };
        result.Success = result.PlaceCats(source.Cats);
        return result;
    }

    public Analysis Clone()
    {
        return new Analysis()
        {
            Source = this.Source, // This reference should be retained rather than cloned
            Success = this.Success,
            Contradiction = this.Contradiction?.Clone() as string,
            Cells = (bool[,])this.Cells.Clone(),
            PlacedCats = CloneList(PlacedCats)
        };
    }

    private List<Cat> CloneList(List<Cat> placedCats)
    {
        var result = new List<Cat>();
        foreach (var cat in placedCats)
        {
            result.Add(new Cat() { Col = cat.Col, Row = cat.Row, Color = cat.Color });
        }
        return result;
    }

    /// <summary>
    /// Mark a list of cats
    /// </summary>
    /// <param name="cats"></param>
    /// <returns></returns>
    public bool PlaceCats(List<Cat> cats)
    {
        foreach (var cat in cats)
        {
            if (!PlaceCat(cat.Row, cat.Col))
            {
                return false;
            }
        }

        return true;
    }
    
    /// <summary>
    /// Place the cat at the specified position and update the crossed out cells
    /// </summary>
    public bool PlaceCat(int row, int col)
    {
        if (Cells[row, col])
        {
            // Can't put a cat there, it's already blocked by some rule.
            return false;
        }

        if (Source.Cats.Any(c => c.Row == row && c.Col == col))
        {
            // There's already a cat there!
            return false;
        }        
        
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
        PlacedCats.Add(new Cat() { Row = row, Col = col, Color = catColor });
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

    /// <summary>
    /// Print the analysis as a chart
    /// </summary>
    public override string ToString()
    {
        var resultChars = new char[Source.Size, Source.Size];
        
        // Draw the board
        for (int row = 0; row < Source.Size; row++)
        {
            for (int col = 0; col < Source.Size; col++)
            {
                resultChars[row, col] = Cells[row, col] ? 'x' : '-';
            }
        }
        
        // Overlay the cats
        foreach (var cat in PlacedCats)
        {
            resultChars[cat.Row, cat.Col] = 'C';
        }
        
        // Convert to a single string
        var sb = new StringBuilder();
        for (int row = 0; row < Source.Size; row++)
        {
            for (int col = 0; col < Source.Size; col++)
            {
                sb.Append(resultChars[row, col]);
            }

            sb.AppendLine();
        }
        return sb.ToString();
    }
}