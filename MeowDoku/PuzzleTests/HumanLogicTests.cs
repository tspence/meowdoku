using MeowDoku.Data;
using MeowDoku.Logic;

namespace PuzzleTests;

[TestClass]
public class HumanLogicTests
{
    [TestMethod]
    public void SimplePuzzle()
    {
        var p = Puzzle.FromStrings([
            "3134", 
            "3332",
            "3334",
            "3344",
        ]);
        var solution = HumanStrategySolver.ExplainPuzzle(p);
        Assert.AreEqual("----C-----\n--C-------\n-----C----\n---------C\nC---------\n--------C-\n------C---\n-C--------\n---C------\n-------C--\n", solution.ToString());
    }
    
    [TestMethod]
    public void ComplexPuzzle()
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
        var solution = HumanStrategySolver.ExplainPuzzle(p);
        Assert.AreEqual("----C-----\n--C-------\n-----C----\n---------C\nC---------\n--------C-\n------C---\n-C--------\n---C------\n-------C--\n", solution.ToString());
    }
}