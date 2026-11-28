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
        PngRenderer.RenderBoard(solution);
    }
}