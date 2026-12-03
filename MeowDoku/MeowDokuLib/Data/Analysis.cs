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
    /// List of available positions per color
    /// </summary>
    public List<List<Position>>? ColorPositions { get; private set; }
    public List<List<Position>>? RowPositions { get; private set; }
    public List<List<Position>>? ColumnPositions { get; private set; }

    
    /// <summary>
    /// Build a new analysis
    /// </summary>
    public static Analysis ScanPuzzle(Puzzle source, bool checkAvailability)
    {
        var result = new Analysis()
        {
            Source = source,
            Cells = new bool[source.Size, source.Size],
            PlacedCats = new List<Cat>(),
        };
        result.PlacedCats.AddRange(source.Cats);
        result.Rescan(checkAvailability);
        return result;
    }

    private void Rescan(bool checkAvailability)
    {
        // Apply Xs to cats
        Success = MarkCats(this.PlacedCats);
        
        // If they want us to check for colors, let's analyze all remaining places and put them in a color dictionary
        // This isn't necessary if we're using the super-fast super-simple brute force solver, so let's skip unless
        // someone asks for it.
        if (checkAvailability)
        {
            RescanAvailablePositions();
        }
    }

    public void RescanAvailablePositions()
    {
        // Create bookmarks for all colors
        ColorPositions = new(Source.Size);
        RowPositions = new(Source.Size);
        ColumnPositions = new(Source.Size);
        for (int i = 0; i < Source.Size; i++)
        {
            ColorPositions.Add(new List<Position>());
            RowPositions.Add(new List<Position>());
            ColumnPositions.Add(new List<Position>());
        }
            
        // For each color, make a list of possible positions remaining
        for (int row = 0; row < Source.Size; row++)
        {
            for (int col = 0; col < Source.Size; col++)
            {
                if (!Cells[row, col])
                {
                    var pos = new Position() { Row = row, Col = col };
                    ColorPositions[Source.Board[row, col]].Add(pos);
                    RowPositions[row].Add(pos);
                    ColumnPositions[col].Add(pos);
                }
            }
        }
    }

    public Analysis Clone()
    {
        var clone = new Analysis()
        {
            Source = this.Source, // This reference should be retained rather than cloned
            Success = this.Success,
            Contradiction = this.Contradiction?.Clone() as string,
            PlacedCats = CloneList(PlacedCats),
            Cells = (bool[,])this.Cells.Clone(),
        };
        
        // Rescan the cats and generate the analysis
        clone.Rescan(this.ColorPositions != null);
        return clone;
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
        // Mark all spots for this cat
        if (!MarkCat(row, col))
        {
            return false;
        }

        var catColor = Source.GetColor(row, col);
        PlacedCats.Add(new Cat() { Row = row, Col = col, Color = catColor });
        return Success;
    }

    private bool MarkCats(List<Cat> catList)
    {
        foreach (var cat in catList)
        {
            if (!MarkCat(cat.Row, cat.Col))
            {
                return false;
            }
        }

        return true;
    }

    private bool MarkCat(int row, int col)
    {
        if (Cells[row, col])
        {
            // Can't put a cat there, it's already blocked by some rule.
            return false;
        }

        // Mark the cells for the row and column
        for (int i = 0; i < Source.Size; i++)
        {
            MarkCell(row, i);
            MarkCell(i, col);
        }

        // Now mark the four corner cells
        MarkCell(row - 1, col - 1);
        MarkCell(row + 1, col - 1);
        MarkCell(row - 1, col + 1);
        MarkCell(row + 1, col + 1);
        
        // Finally, mark all cells with the specified color
        var catColor = Source.GetColor(row, col);
        MarkAllColors(catColor);
        return true;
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

    public void MarkStep(LogicalStep step)
    {
        if (step.PlaceCat != null)
        {
            MarkCat(step.PlaceCat.Row, step.PlaceCat.Col);
            PlacedCats.Add(step.PlaceCat);
        }
        else
        {
            foreach (var pos in step.RuledOutPositions)
            {
                Cells[pos.Row, pos.Col] = true;
            }
        }
    }
}