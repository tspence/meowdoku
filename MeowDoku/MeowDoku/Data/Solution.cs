namespace MeowDoku.Data;

public class Solution
{
    /// <summary>
    /// True if the puzzle has a solution
    /// </summary>
    public bool Success { get; set; }
    
    /// <summary>
    /// The puzzle used to generate this solution
    /// </summary>
    public required Puzzle Source { get; set; }
    
    /// <summary>
    /// The locations of all cats in the solution, if a solution exists
    /// </summary>
    public bool[,]? Cats { get; set; }
}