namespace MeowDoku.Data;

public class ColorAnalysis
{
    /// <summary>
    /// List of available positions per color
    /// </summary>
    public List<List<Position>> ColorPositions { get; private set; }
    public List<List<Position>> RowPositions { get; private set; }
    public List<List<Position>> ColumnPositions { get; private set; }
    public Dictionary<int, HashSet<int>> RowsPerColor { get; private set; }
    public Dictionary<int, HashSet<int>> ColumnsPerColor { get; private set; }
    public Dictionary<int, HashSet<int>> ColorsPerRow { get; private set; }
    public Dictionary<int, HashSet<int>> ColorsPerCol { get; private set; }

    /// <summary>
    /// Construct a more in-depth analysis which takes up a bit of time and memory allocations, so we only do it
    /// if it is needed. It isn't needed for basic brute force algorithms.
    /// </summary>
    public ColorAnalysis(Analysis analysis)
    {
        // Create bookmarks for all colors
        ColorPositions = new(analysis.Source.Size);
        RowPositions = new(analysis.Source.Size);
        ColumnPositions = new(analysis.Source.Size);
        RowsPerColor = new Dictionary<int, HashSet<int>>();
        ColumnsPerColor = new Dictionary<int, HashSet<int>>();
        ColorsPerRow = new Dictionary<int, HashSet<int>>();
        ColorsPerCol = new Dictionary<int, HashSet<int>>();
        for (int i = 0; i < analysis.Source.Size; i++)
        {
            ColorPositions.Add(new List<Position>());
            RowPositions.Add(new List<Position>());
            ColumnPositions.Add(new List<Position>());
            RowsPerColor[i] = new HashSet<int>();
            ColumnsPerColor[i] = new HashSet<int>();
            ColorsPerRow[i] = new HashSet<int>();
            ColorsPerCol[i] = new HashSet<int>();
        }
            
        // For each color, make a list of possible positions remaining
        for (int row = 0; row < analysis.Source.Size; row++)
        {
            for (int col = 0; col < analysis.Source.Size; col++)
            {
                if (!analysis.Cells[row, col])
                {
                    var pos = new Position() { Row = row, Col = col };
                    int color = analysis.Source.Board[row, col];
                    ColorPositions[color].Add(pos);
                    RowPositions[row].Add(pos);
                    ColumnPositions[col].Add(pos);
                    RowsPerColor[color].Add(row);
                    ColumnsPerColor[col].Add(col);
                    ColorsPerCol[col].Add(color);
                    ColorsPerRow[row].Add(color);
                }
            }
        }
    }
}