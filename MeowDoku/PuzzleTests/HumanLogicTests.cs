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
        Assert.HasCount(4, solution.Steps);
        Assert.AreEqual("The color 1 has only one spot left: [0, 1]", solution.Steps[0].Explanation);
        Assert.AreEqual("The row 1 has only one spot left: [1, 3]", solution.Steps[1].Explanation);
        Assert.AreEqual("The color 4 has only one spot left: [3, 2]", solution.Steps[2].Explanation);
        Assert.AreEqual("The color 3 has only one spot left: [2, 0]", solution.Steps[3].Explanation);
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