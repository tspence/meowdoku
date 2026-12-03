namespace MeowDoku.Exceptions;

public class InvalidPuzzleException : Exception
{
    public InvalidPuzzleException(string s)
    {
        Contradiction = s;
    }
    
    public string Contradiction { get; set; }
}