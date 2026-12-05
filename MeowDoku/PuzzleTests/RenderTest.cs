using MeowDoku.Data;
using MeowDoku.Logic;
using MeowDoku.Render;

namespace PuzzleTests;

[TestClass]
public class RenderTest
{
    [TestMethod]
    public async Task BasicRender()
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
        await PngRenderer.RenderBoard(solution.Source, null, 100, "BasicRender");
    }
    
    [TestMethod]
    public async Task Level565()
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
        await PngRenderer.RenderBoard(solution.Source, null, 100, "Level565");
    }
}