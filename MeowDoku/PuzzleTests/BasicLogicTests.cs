using MeowDoku.Data;
using MeowDoku.Logic;

// Parallelize at class level with 2 worker threads
[assembly: Parallelize(Workers = 2, Scope = ExecutionScope.ClassLevel)]

namespace PuzzleTests;

[TestClass]
public sealed class BasicLogicTests
{
    [TestMethod]
    public void SimplestPossible()
    {
        var p = Puzzle.FromStrings([
            "1234",
            "1234",
            "1234",
            "1234",
        ]);
        Console.WriteLine(p);
        Assert.AreEqual("1234\n1234\n1234\n1234\n", p.ToString());
        
        // Analyze the puzzle
        var a = Analysis.ScanPuzzle(p, false);
        Console.WriteLine(a);
        Assert.IsTrue(a.Success);
        
        // Place a cat and scan again
        a.PlaceCat(0, 0);
        Console.WriteLine(a);
        Assert.IsTrue(a.Success);
        
        // Alright, let's try solving this puzzle
        var solution = BruteForceSolver.SolvePuzzle(p);
        Assert.IsNotNull(solution);
        Console.WriteLine(solution);
        Assert.AreEqual("-C--\n---C\nC---\n--C-\n", solution.ToString());
    }
    
    [TestMethod]
    public void OnePuzzleExample()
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
        Assert.IsNotNull(solution);
        Assert.AreEqual("----C-----\n--C-------\n-----C----\n---------C\nC---------\n--------C-\n------C---\n-C--------\n---C------\n-------C--\n", solution.ToString());
    }
    
    [TestMethod]
    public void GoldenFishExampleLevel()
    {
        var p = Puzzle.FromStrings([
            "TTTTTVVVV",
            "TTNNTTRVV",
            "YYNTTTRRE",
            "YPNGTTBRE",
            "YPNGGGBRR",
            "YPNGGGBBB",
            "YPNGGGBBB",
            "YPNGGGNBB",
            "PPNNNNNBB",
        ]);
        var solution = BruteForceSolver.SolvePuzzle(p);
        Assert.IsNotNull(solution);
        Console.WriteLine(solution);
        Assert.AreEqual("-----C---\n--C------\n--------C\n----C----\n-------C-\nC--------\n------C--\n---C-----\n-C-------\n", solution.ToString());
    }
        
    [TestMethod]
    public void Level563()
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
        var solution = BruteForceSolver.SolvePuzzle(p);
        Assert.IsNotNull(solution);
        Console.WriteLine(solution);
        Assert.AreEqual("---------C\nC---------\n--------C-\n---C------\n-------C--\n-----C----\n-C--------\n------C---\n----C-----\n--C-------\n", solution.ToString());
    }
    
    [TestMethod]
    public void Level668()
    {
        var p = Puzzle.FromStrings([
            "BOOOOGGGPP",
            "BOOOOGGGGP",
            "BBOOOOOOGG",
            "BOOOOOSRRR",
            "BBMMOSSSRR",
            "BBMMOSSFRR",
            "BBMMYYSFFR",
            "BBMMYYFFFR",
            "BBBMMMTFFR",
            "BBBTTTTFFR"
        ]);
        var solution = BruteForceSolver.SolvePuzzle(p);
        Assert.IsNotNull(solution);
        Console.WriteLine(solution);
        Assert.AreEqual("--------C-\n-C--------\n---------C\n-------C--\n-----C----\n--C-------\n----C-----\n------C---\nC---------\n---C------\n", solution.ToString());
    }
}