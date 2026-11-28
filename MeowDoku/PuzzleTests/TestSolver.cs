using MeowDoku.Data;
using MeowDoku.Logic;

namespace PuzzleTests;

public class TestSolver
{
    [TestMethod]
    public void TedsPuzzle()
    {
        var p = Puzzle.FromStrings([
            "GGSSSSPPPP",
            "RGGSSPPPTT",
            "RRRRRPTTTT",
            "RRRRTTTTOT",
            "RBCCTTTOOO",
            "BBCCCCOOOO",
            "BBYCCCCCOO",
            "BBYCCVVVVO",
            "YYYYVVVVOO",
            "YYYVVVVVOO"
        ]);
        var solution = BruteForceSolver.SolvePuzzle(p);
    }
}