namespace MeowDoku.Exceptions;

public class InvalidPuzzleException : Exception
{
    public InvalidPuzzleException(string s)
    {
        Message = s;
    }
    
    public string Message { get; set; }
}