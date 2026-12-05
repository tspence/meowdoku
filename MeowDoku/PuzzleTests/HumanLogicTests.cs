using MeowDoku.Data;
using MeowDoku.Logic;
using MeowDoku.Render;

namespace PuzzleTests;

[TestClass]
public class HumanLogicTests
{
    [TestMethod]
    public void SimplePuzzle()
    {
        var p = Puzzle.FromStrings([
            "RGRB",
            "RRRY",
            "RRRB",
            "RRBB"
        ]);
        var solution = HumanStrategySolver.ExplainPuzzle(p);
        Assert.HasCount(4, solution.Steps);
        Assert.AreEqual("The color G has only one spot left: [0, 1]", solution.Steps[0].Explanation);
        Assert.AreEqual("The row 1 has only one spot left: [1, 3]", solution.Steps[1].Explanation);
        Assert.AreEqual("The color B has only one spot left: [3, 2]", solution.Steps[2].Explanation);
        Assert.AreEqual("The color R has only one spot left: [2, 0]", solution.Steps[3].Explanation);
    }
    
    [TestMethod]
    public async Task ComplexPuzzle1()
    {
        var p = Puzzle.FromStrings([
            "SSSSSSSNNE",
            "YSSSSSNNNE",
            "BSSSSNNNNN",
            "BSVSNNNNNN",
            "BSVVNGGGNN",
            "BOOVVVVGGG",
            "BBOVOOVVGG",
            "BBOOOOOGGG",
            "BBTTTOOOOG",
            "BBPPTTTTOG"
        ]);
        var solution = HumanStrategySolver.ExplainPuzzle(p);
        Assert.IsNotNull(solution);
        await PngRenderer.RenderBoard(solution.Source, solution.Analysis,100, "step0");
        var analysis = solution.Analysis;
        for (int i = 0; i < solution.Steps.Count; i++)
        {
            analysis.MarkStep(solution.Steps[i]);
            await PngRenderer.RenderBoard(solution.Source, solution.Analysis, 100, $"step{i}");
        }
    }
    
    [TestMethod]
    public void ComplexPuzzle2()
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
        Assert.IsNotNull(solution);
    }
}