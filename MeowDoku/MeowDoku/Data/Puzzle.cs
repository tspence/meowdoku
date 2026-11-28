using System.Text;
using MeowDoku.Exceptions;
using Microsoft.VisualBasic.CompilerServices;

namespace MeowDoku.Data;

public class Puzzle
{
    /// <summary>
    /// The dimensions of the puzzle: always a square
    /// </summary>
    public int Size { get; set; }

    /// <summary>
    /// 2D array containing color for each square on the board
    /// </summary>
    public required int[,] Board { get; set; } 

    /// <summary>
    /// 2D array indicating which squares contain a cat. Since some puzzles come with a cat pre-selected,
    /// this can be either empty or have one or more cats already filled in.
    /// </summary>
    public required bool[,] Cats { get; set; }
    
    /// <summary>
    /// We store colors internally as integers; this table provides a lookup for their names.
    /// </summary>
    public required char[] ColorNames { get; set; }

    /// <summary>
    /// Construct a board from a simple representation of the board as a 2D array of characters
    /// </summary>
    public static Puzzle FromStrings(string[] lines)
    {
        int size = lines.Length;
        var colorNames = new List<char>();
        var colorLookup = new Dictionary<char, int>();
        var board = new int[size, size];
        int row = 0;
        foreach (var line in lines)
        {
            if (line.Length != size)
            {
                throw new InvalidPuzzleException($"Puzzle must be {size} x {size} exactly");
            }
            
            // Extract each color from the string
            int col = 0;
            foreach (char color in line)
            {
                if (!colorLookup.TryGetValue(color, out var index))
                {
                    colorLookup.Add(color, colorNames.Count);
                    index = colorNames.Count;
                    colorNames.Add(color);
                }  
                board[row, col] = index;
                col++;
            }

            row++;
        }

        return new Puzzle()
        {
            Size = size,
            Board = board,
            Cats = new bool[size, size],
            ColorNames = colorNames.ToArray(),
        };
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                sb.Append(ColorNames[Board[row, col]]);
            }

            sb.AppendLine();
        }
        return sb.ToString();
    }
}

