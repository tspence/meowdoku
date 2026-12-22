using System.Text;
using MeowDoku.Exceptions;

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
    /// List of cat positions within the puzzle. This can be an empty list or some cats can be filled in.
    /// </summary>
    public required List<Cat> Cats { get; set; }
    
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
            Cats = new(),
            ColorNames = colorNames.ToArray(),
        };
    }

    public Puzzle? CloneWithCats(List<Cat> cats, int row, int col)
    {
        var newPuzzle = new Puzzle()
        {
            Size = this.Size,
            Cats = new List<Cat>(),
            Board = this.Board,
            ColorNames = this.ColorNames,
        };
        newPuzzle.Cats.AddRange(newPuzzle.Cats);
        newPuzzle.Cats.AddRange(cats);
        
        // What does this new cat look like? Is it allowed to exist?
        var newCat = new Cat() { Row = row, Col = col, Color = GetColor(row, col) };
        if (newPuzzle.Cats.Any(c => c.Color == newCat.Color))
        {
            return null;
        }
        newPuzzle.Cats.Add(newCat);
        return newPuzzle;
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

    public char GetColor(int row, int col)
    {
        return ColorNames[Board[row, col]];
    }

    public static Puzzle Basic(int size)
    {
        var colorNames = new List<char>();
        var board = new int[size, size];
        for (int row = 0; row < size; row++)
        {
            colorNames.Add((char)('A' + row));
        }

        return new Puzzle()
        {
            Size = size,
            Board = board,
            Cats = new(),
            ColorNames = colorNames.ToArray(),
        };
    }

    public static Puzzle FromSingleString(string gridColors)
    {
        for (int i = 8; i < 13; i++)
        {
            if (gridColors.Length == i * i)
            {
                string[] chunks = gridColors
                    .Chunk(i)
                    .Select(chunk => new string(chunk))
                    .ToArray();
                return FromStrings(chunks);
            }
        }

        throw new Exception($"Invalid puzzle size: {gridColors.Length} is not an 8x8 or 12x12 puzzle.");
    }
}

