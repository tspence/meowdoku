using MeowDoku.Data;
using MeowDoku.Logic;

// Parallelize at class level with 2 worker threads
[assembly: Parallelize(Workers = 2, Scope = ExecutionScope.ClassLevel)]

namespace PuzzleTests;

[TestClass]
public sealed class BasicLogic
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
        var a = Analysis.ScanPuzzle(p);
        Console.WriteLine(a);
        Assert.IsTrue(a.Success);
        
        // Place a cat and scan again
        a.PlaceCat(0, 0);
        Console.WriteLine(a);
        Assert.IsTrue(a.Success);
        
        // Alright, let's try solving this puzzle
        var solution = BruteForceSolver.SolvePuzzle(p);
        Console.WriteLine(solution);
        Assert.AreEqual("-C--\n---C\nC---\n--C-\n", solution.ToString());
    }
    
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
        Assert.AreEqual("----C-----\n--C-------\n-----C----\n---------C\nC---------\n--------C-\n------C---\n-C--------\n---C------\n-------C--\n", solution.ToString());
    }
}