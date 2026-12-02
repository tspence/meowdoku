namespace MeowDoku.Data;

public class Explanation
{
    public required Puzzle Source { get; set; }
    public required List<LogicalStep> Steps { get; set; }
    public required Analysis Analysis { get; set; }

    public Analysis ApplyStep(Analysis analysis, LogicalStep step)
    {
        Steps.Add(step);
        Console.WriteLine(step.Explanation);
        var newAnalysis = analysis.Clone();
        if (step.PlaceCat != null)
        {
            newAnalysis.PlaceCat(step.PlaceCat.Row, step.PlaceCat.Col);
            newAnalysis.RescanAvailablePositions();
        }
        else
        {
            foreach (var pos in step.RuledOutPositions)
            {
                newAnalysis.Cells[pos.Row, pos.Col] = true;
            }
        }

        return newAnalysis;
    }
}