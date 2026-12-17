using MeowDoku.Data;

namespace MeowDoku.Logic;

public class HumanStrategySolver
{
    public static Explanation ExplainPuzzle(Puzzle puzzle)
    {
        // Do a deep analysis and include color breakdowns
        var analysis = Analysis.ScanPuzzle(puzzle, true);
        LogicalStep? step;
        var explanation = new Explanation()
        {
            Source = puzzle,
            Analysis = analysis,
            Steps = new(),
        };

        while (true)
        {
            // List of logical deductions in order of generalized value:
            // 1. Only one open spot in a row/col/color: must be a cat!
            step = CheckForRequiredCats(analysis);
            if (step != null)
            {
                analysis = explanation.ApplyStep(analysis, step);
                continue;
            }
            
            // 2. All available spaces of one color are in a row/col: all other colors can be excluded from that row/col
            step = CheckForSingleRowOrColumnColors(analysis);
            if (step != null)
            {
                analysis = explanation.ApplyStep(analysis, step);
                continue;
            }
            
            // 3. Check all available positions - if there was a cat in them, would it block out an entire color?
            step = CheckForColorBlockingSpots(analysis);
            if (step != null)
            {
                analysis = explanation.ApplyStep(analysis, step);
                continue;
            }

            // 4. N rows/cols have only N colors - blank out all colors outside of those N rows.
            //      For example, within four columns there only exist four different colors; therefore, all of those colors in other columns cannot be it.
            // 5. N colors only have available spots within N rows/cols - all other colors in those rows/cols cannot be it.
            // 6. Test individual cells for contradictions.
            step = CheckForContradictions(analysis);
            if (step != null)
            {
                analysis = explanation.ApplyStep(analysis, step);
                continue;
            }
            
            // Nothing we can do, give up
            break;
        }

        return explanation;
    }

    private static LogicalStep? CheckForContradictions(Analysis analysis)
    {
        
        // Iterate through all available positions
        for (int row = 0; row < analysis.Source.Size; row++)
        {
            for (int col = 0; col < analysis.Source.Size; col++)
            {
                // If this cell is available, check if marking it would block out an entire color
                if (!analysis.Cells[row, col])
                {
                    // If we put a cat here, does this puzzle have a solution?
                    var hypothesis = analysis.Source.CloneWithCats(analysis.PlacedCats, row, col);
                    if (hypothesis != null)
                    {
                        var solution = BruteForceSolver.SolvePuzzle(hypothesis);
                        if (solution == null)
                        {
                            return new LogicalStep()
                            {
                                Explanation = $"The cell [{row}, {col}] can't have a cat, because placing a cat here would lead to contradictions.",
                                PlaceCat = null,
                                RuledOutPositions = [new Position() { Row = row, Col = col }],
                            };
                        }
                    }
                }
            }
        }

        // Didn't find anything
        return null;
    }

    private static LogicalStep? CheckForColorBlockingSpots(Analysis analysis)
    {
        // Iterate through all available positions
        for (int row = 0; row < analysis.Source.Size; row++)
        {
            for (int col = 0; col < analysis.Source.Size; col++)
            {
                var thisCellColor = analysis.Source.Board[row, col];
                // If this cell is available, check if marking it would block out an entire color
                if (!analysis.Cells[row, col])
                {
                    var hypothesis = analysis.Source.CloneWithCats(analysis.PlacedCats, row, col);
                    if (hypothesis != null)
                    {
                        var check = Analysis.ScanPuzzle(hypothesis, true);
                        
                        // If the new analysis has any colors with zero spaces, but there were candidates in the old
                        // one, this cell can't be a cat
                        for (int i = 0; i < analysis.Source.Size; i++)
                        {
                            if (i != thisCellColor && check.ColorPositions![i].Count == 0 && analysis.ColorPositions![i].Count > 0)
                            {
                                return new LogicalStep()
                                {
                                    Explanation = $"The cell [{row}, {col}] can't have a cat: "
                                                  + $"it would block all available spaces for color {analysis.Source.ColorNames[i]}",
                                    PlaceCat = null,
                                    RuledOutPositions = [new Position() { Row = row, Col = col }],
                                };
                            }
                        }
                    }
                }
            }
        }

        // Didn't find anything
        return null;
    }

    private static LogicalStep? CheckForSingleRowOrColumnColors(Analysis analysis)
    {
        if (analysis.ColorPositions == null || analysis.RowPositions == null || analysis.ColumnPositions == null)
        {
            throw new Exception("Must have analyzed color positions to call this method");
        }

        // Check each color to see if it's in a single row or column
        for (int i = 0; i < analysis.Source.Size; i++)
        {
            if (analysis.ColorPositions[i].Count > 0)
            {
                var row = analysis.ColorPositions[i][0].Row;
                var col = analysis.ColorPositions[i][0].Col;

                // Is this color in a single row?
                if (analysis.ColorPositions[i].All(cp => cp.Row == row))
                {
                    List<Position> ruledOutPositions = new();
                    for (int c = 0; c < analysis.Source.Size; c++)
                    {
                        if (!analysis.Cells[row, c] && analysis.Source.Board[row, c] != i)
                        {
                            ruledOutPositions.Add(new Position() { Row = row, Col = c });
                        }
                    }

                    if (ruledOutPositions.Count > 0)
                    {
                        return new LogicalStep()
                        {
                            Explanation =
                                $"All remaining spots for color {analysis.Source.ColorNames[i]} are in row {row} - exclude other colors.",
                            RuledOutPositions = ruledOutPositions,
                        };
                    }
                }
                
                
                // Is this color in a single column?
                if (analysis.ColorPositions[i].All(cp => cp.Col == col))
                {
                    List<Position> ruledOutPositions = new();
                    for (int r = 0; r < analysis.Source.Size; r++)
                    {
                        if (!analysis.Cells[r, col] && analysis.Source.Board[r, col] != i)
                        {
                            ruledOutPositions.Add(new Position() { Row = r, Col = col });
                        }
                    }

                    if (ruledOutPositions.Count > 0)
                    {
                        return new LogicalStep()
                        {
                            Explanation =
                                $"All remaining spots for color {analysis.Source.ColorNames[i]} are in column {col} - exclude other colors.",
                            RuledOutPositions = ruledOutPositions,
                        };
                    }
                }
            }
        }

        // No ideas found, sorry!
        return null;
    }

    /// <summary>
    /// Check to see if there are any obvious places remaining where a cat must live
    /// 1. Are there any colors with only one free spot? Must be a cat!
    /// 2. Are there any rows with only one free spot? Must be a cat!
    /// 3. Are there any columns with only one free spot? Must be a cat!
    /// </summary>
    private static LogicalStep? CheckForRequiredCats(Analysis analysis)
    {
        if (analysis.ColorPositions == null || analysis.RowPositions == null || analysis.ColumnPositions == null)
        {
            throw new Exception("Must have analyzed color positions to call this method");
        }
        
        // Check all rows, columns, and colors for last remaining spots!
        for (int i = 0; i < analysis.Source.Size; i++)
        {
            if (analysis.ColorPositions[i].Count == 1)
            {
                var cell = analysis.ColorPositions[i][0];
                return new LogicalStep()
                {
                    Explanation =
                        $"The color {analysis.Source.ColorNames[i]} has only one spot left: [{cell.Row}, {cell.Col}]",
                    PlaceCat = new Cat() { Row = cell.Row, Col = cell.Col, Color = analysis.Source.ColorNames[i] },
                    RuledOutPositions = new(),
                };
            }

            if (analysis.RowPositions[i].Count == 1)
            {
                var cell = analysis.RowPositions[i][0];
                return new LogicalStep()
                {
                    Explanation =
                        $"The row {i} has only one spot left: [{cell.Row}, {cell.Col}]",
                    PlaceCat = new Cat() { Row = cell.Row, Col = cell.Col, Color = analysis.Source.GetColor(cell.Row, cell.Col) },
                    RuledOutPositions = new(),
                };
            }
            
            if (analysis.ColumnPositions[i].Count == 1)
            {
                var cell = analysis.ColumnPositions[i][0];
                return new LogicalStep()
                {
                    Explanation =
                        $"The column {i} has only one spot left: [{cell.Row}, {cell.Col}]",
                    PlaceCat = new Cat() { Row = cell.Row, Col = cell.Col, Color = analysis.Source.GetColor(cell.Row, cell.Col) },
                    RuledOutPositions = new(),
                };
            }
        }
        
        // No obvious spots, keep going
        return null;
    }
}