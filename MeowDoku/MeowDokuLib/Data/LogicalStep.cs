namespace MeowDoku.Data;

public class LogicalStep
{
    /// <summary>
    /// A human readable explanation of why we are taking this action
    /// </summary>
    public string Explanation { get; set; } = string.Empty;
    
    /// <summary>
    /// If this logical step involves placing a cat, this is where it goes
    /// </summary>
    public Cat? PlaceCat { get; set; }

    /// <summary>
    /// List of positions that are ruled out by this action
    /// </summary>
    public List<Position> RuledOutPositions { get; set; } = new();
    
    /// <summary>
    /// Record of where we are at this step
    /// </summary>
    public Analysis Analysis { get; set; } = new();

    /// <summary>
    /// Indicate that the human solver failed
    /// </summary>
    /// <returns></returns>
    public static LogicalStep GiveUp()
    {
        return new LogicalStep()
        {
            Explanation = "No more steps found.",
            PlaceCat = null,
            RuledOutPositions = new(),
        };
    }
}