namespace BSDS;

public static class Debugger
{
    public static void Error(string message) => Console.WriteLine($"[ERROR] {message}");
    public static void Warning(string message) => Console.WriteLine($"[WARN] {message}");
}
