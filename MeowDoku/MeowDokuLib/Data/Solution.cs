using System.Text;

namespace MeowDoku.Data;

public class Solution
{
    /// <summary>
    /// The puzzle used to generate this solution
    /// </summary>
    public required Puzzle Source { get; set; }
    
    /// <summary>
    /// The locations of all cats in the solution
    /// </summary>
    public required List<Cat> Cats { get; set; }
    
    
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
                resultChars[row, col] = '-';
            }
        }
        
        // Overlay the cats
        foreach (var cat in Cats)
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