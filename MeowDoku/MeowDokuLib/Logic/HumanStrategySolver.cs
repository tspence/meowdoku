using MeowDoku.Data;

namespace MeowDoku.Logic;

public class HumanStrategySolver
{
    public static Explanation ExplainPuzzle(Puzzle puzzle)
    {
        // Do a deep analysis and include color breakdowns
        var analysis = Analysis.ScanPuzzle(puzzle);
        LogicalStep? step;
        var explanation = new Explanation()
        {
            Source = puzzle,
            Analysis = analysis,
            Steps = new(),
        };

        while (analysis.PlacedCats.Count < analysis.Source.Size)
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
            
            // 3. N rows/cols have only N colors - blank out all colors outside of those N rows.
            //      For example, within four columns there only exist four different colors; therefore, all of those colors in other columns cannot be it.
            step = CheckForLimitedColorRowsOrColumns(analysis);
            if (step != null)
            {
                analysis = explanation.ApplyStep(analysis, step);
                continue;
            }
            
            // 4. Check all available positions - if there was a cat in them, would it block out an entire color?
            step = CheckForColorBlockingSpots(analysis);
            if (step != null)
            {
                analysis = explanation.ApplyStep(analysis, step);
                continue;
            }

            // 5. N colors only have available spots within N rows/cols - all other colors in those rows/cols cannot be it.
            // 6. Test individual cells for contradictions.
            step = CheckForContradictions(analysis);
            if (step != null)
            {
                analysis = explanation.ApplyStep(analysis, step);
                continue;
            }
            
            // Nothing we can do, give up
            step = LogicalStep.GiveUp();
            explanation.ApplyStep(analysis, step);
            break;
        }

        return explanation;
    }

    private static LogicalStep? CheckForLimitedColorRowsOrColumns(Analysis analysis)
    {
        var colorAnalysis = analysis.GetColorAnalysis();
        
        // This logic uses a specific quirk of Meowdoku: since colored cells are not distributed randomly, but
        // are instead clustered together, there tend to be sides of the board that only have a few colors.
        //
        // This search identifies a set of 4 or fewer rows OR columns that have ALL of the remaining cells in
        // the same number of colors. For example, if ALL of the remaining cells for colors Blue, Red, Yellow, Green
        // are in rows 1, 2, 3, 4, you can exclude all other colors in those rows.
        //
        // Our plan is:
        //     * Identify, for each color, which rows and columns are valid. (Done by the color analysis)
        //     * For each color, check to see how many rows and columns are remaining valid choices.
        //     * Check to see if the lists are congruent
        // 
        for (int color = 0; color < analysis.Source.Size; color++)
        {
            // Check rows for paired/tripled/etc colors
            var thisColorRows = colorAnalysis.RowsPerColor[color];
            if (thisColorRows.Count > 1 && thisColorRows.Count <= 6)
            {
                HashSet<int> matches = new();
                matches.Add(color);
                for (int otherColor = 0; otherColor < analysis.Source.Size; otherColor++)
                {
                    if (color != otherColor)
                    {
                        var otherColorRows = colorAnalysis.RowsPerColor[otherColor];
                        
                        // Testing count is faster than testing subset, so check that first
                        if (otherColorRows.Count > 0 && otherColorRows.Count <= thisColorRows.Count && otherColorRows.IsSubsetOf(thisColorRows))
                        {
                            matches.Add(otherColor);
                        }
                    }
                }
                
                // Did we identify the correct number of matches?
                if (matches.Count == thisColorRows.Count)
                {
                    // Identify all other positions within those rows that can be excluded
                    var ruledOutPositions = new List<Position>();
                    foreach (var row in thisColorRows)
                    {
                        for (int i = 0; i < analysis.Source.Size; i++)
                        {
                            var thisCellColor = analysis.Source.Board[row, i];
                            if (!analysis.Cells[row, i] && !matches.Contains(thisCellColor))
                            {
                                ruledOutPositions.Add(new Position() { Row = row, Col = i });
                            }
                        }                        
                    }

                    // Only report this as an option if there's one or more cells we can exclude
                    if (ruledOutPositions.Count > 0)
                    {
                        return new LogicalStep()
                        {
                            Explanation =
                                $"The {thisColorRows.Count} rows {string.Join(',', thisColorRows)} have exactly {thisColorRows.Count} colors. Exclude all other colors from these rows.",
                            PlaceCat = null,
                            RuledOutPositions = ruledOutPositions,
                        };
                    }
                }
            }
            
            // Check columns for paired/tripled/etc colors
            var thisColorColumns = colorAnalysis.ColumnsPerColor[color];
            if (thisColorColumns.Count > 1 && thisColorColumns.Count <= 6)
            {
                HashSet<int> matches = new();
                matches.Add(color);
                for (int otherColor = 0; otherColor < analysis.Source.Size; otherColor++)
                {
                    if (color != otherColor)
                    {
                        var otherColorColumns = colorAnalysis.ColumnsPerColor[otherColor];
                        
                        // Testing count is faster than testing subset, so check that first
                        if (otherColorColumns.Count > 0 && otherColorColumns.Count <= thisColorRows.Count && otherColorColumns.IsSubsetOf(thisColorRows))
                        {
                            matches.Add(otherColor);
                        }
                    }
                }
                
                // Did we identify the correct number of matches?
                if (matches.Count == thisColorColumns.Count)
                {
                    // Identify all other positions within those rows that can be excluded
                    var ruledOutPositions = new List<Position>();
                    foreach (var col in thisColorColumns)
                    {
                        for (int i = 0; i < analysis.Source.Size; i++)
                        {
                            var thisCellColor = analysis.Source.Board[i, col];
                            if (!analysis.Cells[i, col] && !matches.Contains(thisCellColor))
                            {
                                ruledOutPositions.Add(new Position() { Row = i, Col = col });
                            }
                        }                        
                    }

                    // Only report this as an option if there's one or more cells we can exclude
                    if (ruledOutPositions.Count > 0)
                    {
                        return new LogicalStep()
                        {
                            Explanation =
                                $"The {thisColorColumns.Count} columns {string.Join(',', thisColorColumns)} have exactly {thisColorColumns.Count} colors. Exclude all other colors from these columns.",
                            PlaceCat = null,
                            RuledOutPositions = ruledOutPositions,
                        };
                    }
                }
            }
        }

        return null;
    }

    private static LogicalStep? CheckForContradictions(Analysis analysis)
    {
        // Pick the color with the fewest available spaces, and check its spaces
        var colorAnalysis = analysis.GetColorAnalysis();
        var colorsSortedByRemainingPositions = colorAnalysis.ColorPositions.OrderBy(cp => cp.Count);
        
        // Iterate through all available positions
        foreach (var colorPositions in colorsSortedByRemainingPositions)
        {
            foreach (var cell in colorPositions)
            {
                // If this cell is available, check if marking it would block out an entire color
                if (!analysis.Cells[cell.Row, cell.Col])
                {
                    // If we put a cat here, does this puzzle have a solution?
                    var hypothesis = analysis.Source.CloneWithCats(analysis.PlacedCats, cell.Row, cell.Col);
                    if (hypothesis != null)
                    {
                        var solution = BruteForceSolver.SolvePuzzle(hypothesis);
                        if (solution == null)
                        {
                            return new LogicalStep()
                            {
                                Explanation =
                                    $"The cell [{cell.Row}, {cell.Col}] can't have a cat, because placing a cat here would lead to contradictions.",
                                PlaceCat = null,
                                RuledOutPositions = [new Position() { Row = cell.Row, Col = cell.Col }],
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
        var colorAnalysis = analysis.GetColorAnalysis();
        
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
                        var check = Analysis.ScanPuzzle(hypothesis);
                        var checkColorAnalysis = check.GetColorAnalysis();
                        
                        // If the new analysis has any colors with zero spaces, but there were candidates in the old
                        // one, this cell can't be a cat
                        for (int i = 0; i < analysis.Source.Size; i++)
                        {
                            if (i != thisCellColor && checkColorAnalysis.ColorPositions[i].Count == 0 && colorAnalysis.ColorPositions[i].Count > 0)
                            {
                                return new LogicalStep()
                                {
                                    Explanation = $"The cell [{row}, {col}] can't have a cat: "
                                                  + $"it would block all available spaces for color {i}",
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
        var colorAnalysis = analysis.GetColorAnalysis();

        // Check each color to see if it's in a single row or column
        for (int i = 0; i < analysis.Source.Size; i++)
        {
            if (colorAnalysis.ColorsPerRow[i].Count == 1)
            {
                var freeCell = colorAnalysis.RowPositions[i][0];
                var color = analysis.Source.Board[freeCell.Row, freeCell.Col];
                List<Position> ruledOutPositions = new();
                foreach (var pos in colorAnalysis.ColorPositions[color])
                {
                    if (pos.Row != i && !analysis.Cells[pos.Row, pos.Col])
                    {
                        ruledOutPositions.Add(pos);
                    }
                }

                if (ruledOutPositions.Count > 0)
                {
                    return new LogicalStep()
                    {
                        Explanation =
                            $"All remaining spots for row {i} are of color {color} - exclude other colors.",
                        RuledOutPositions = ruledOutPositions,
                    };
                }
            }


            // Is this color in a single column?
            if (colorAnalysis.ColorsPerCol[i].Count == 1)
            {
                var freeCell = colorAnalysis.ColumnPositions[i][0];
                var color = analysis.Source.Board[freeCell.Row, freeCell.Col];
                List<Position> ruledOutPositions = new();
                foreach (var pos in colorAnalysis.ColorPositions[color])
                {
                    if (pos.Col != i && !analysis.Cells[pos.Row, pos.Col])
                    {
                        ruledOutPositions.Add(pos);
                    }
                }

                if (ruledOutPositions.Count > 0)
                {
                    return new LogicalStep()
                    {
                        Explanation =
                            $"All remaining spots for column {i} are color {color} - exclude other colors.",
                        RuledOutPositions = ruledOutPositions,
                    };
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
        var colorAnalysis = analysis.GetColorAnalysis();
        
        // Check all rows, columns, and colors for last remaining spots!
        for (int i = 0; i < analysis.Source.Size; i++)
        {
            if (colorAnalysis.ColorPositions[i].Count == 1)
            {
                var cell = colorAnalysis.ColorPositions[i][0];
                return new LogicalStep()
                {
                    Explanation =
                        $"The color {i} has only one spot left. Place the cat of color {analysis.Source.Board[cell.Row, cell.Col]} at [{cell.Row}, {cell.Col}]",
                    PlaceCat = new Cat() { Row = cell.Row, Col = cell.Col, Color = analysis.Source.ColorNames[i] },
                    RuledOutPositions = new(),
                };
            }

            if (colorAnalysis.RowPositions[i].Count == 1)
            {
                var cell = colorAnalysis.RowPositions[i][0];
                return new LogicalStep()
                {
                    Explanation =
                        $"The row {i} has only one spot left. Place the cat of color {analysis.Source.Board[cell.Row, cell.Col]} at [{cell.Row}, {cell.Col}]",
                    PlaceCat = new Cat() { Row = cell.Row, Col = cell.Col, Color = analysis.Source.GetColor(cell.Row, cell.Col) },
                    RuledOutPositions = new(),
                };
            }
            
            if (colorAnalysis.ColumnPositions[i].Count == 1)
            {
                var cell = colorAnalysis.ColumnPositions[i][0];
                return new LogicalStep()
                {
                    Explanation =
                        $"The column {i} has only one spot left. Place the cat of color {analysis.Source.Board[cell.Row, cell.Col]} at [{cell.Row}, {cell.Col}]",
                    PlaceCat = new Cat() { Row = cell.Row, Col = cell.Col, Color = analysis.Source.GetColor(cell.Row, cell.Col) },
                    RuledOutPositions = new(),
                };
            }
        }
        
        // No obvious spots, keep going
        return null;
    }
}