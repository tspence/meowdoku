using MeowDoku.Data;
using MeowDoku.Logic;
using MeowDoku.Render;

namespace PuzzleTests;

[TestClass]
public class RenderTest
{
    [TestMethod]
    public void BasicRender()
    {
        var p = Puzzle.FromStrings([
            "YYYYPPVVV",
            "YYTYTPGVV",
            "YYTYTPPOV",
            "YCTYTPPOO",
            "TCTTTTPBB",
            "TTTTPPPPB",
            "TNPPPPBPB",
            "TNPNPBBPB",
            "TNNNBBBBB",
        ]);
        var solution = BruteForceSolver.SolvePuzzle(p);
        Assert.IsNotNull(solution);
        PngRenderer.RenderBoard(solution, "BasicRender");
    }
    
    [TestMethod]
    public void Level565()
    {
        var p = Puzzle.FromStrings([
            "PPPNNNNYYYY",
            "PPNNNNNYVVV",
            "PBNGGGTTTVV",
            "PBBBGGGTVVV",
            "OBBBGTTTVVV",
            "OOBBBTTTTVV",
            "OOBSSTTEEEV",
            "OSSSSTTEEEE",
            "RRSSSTEEEEE",
            "RRSSRTEEEEE",
            "RRRRRREEEEE"
        ]);
        var solution = BruteForceSolver.SolvePuzzle(p);
        Assert.IsNotNull(solution);
        PngRenderer.RenderBoard(solution, "Level565");
    }
}