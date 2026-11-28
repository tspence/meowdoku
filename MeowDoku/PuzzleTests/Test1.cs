using MeowDoku.Data;
using MeowDoku.Logic;

// Parallelize at class level with 2 worker threads
[assembly: Parallelize(Workers = 2, Scope = ExecutionScope.ClassLevel)]

namespace PuzzleTests;

[TestClass]
public sealed class Test1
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
        Assert.AreEqual("1234\n1234\n1234\n1234\n", p.ToString());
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
    }
}