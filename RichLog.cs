using System.Runtime.CompilerServices;
namespace backend.tools;

public static class RichLog
{
    public static void Console(string message, [CallerFilePath] string sourceFilePath = "")
    {
        System.Console.ForegroundColor = ConsoleColor.Red;
        System.Console.Write($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{Path.GetFileNameWithoutExtension(sourceFilePath)}] ");
        System.Console.ResetColor();
        System.Console.WriteLine(message);
    }

    public static void Console(Exception ex, string message, [CallerFilePath] string sourceFilePath = "")
    {
        System.Console.ForegroundColor = ConsoleColor.Green;
        System.Console.Write($"DEBUG [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{Path.GetFileNameWithoutExtension(sourceFilePath)}] ");
        System.Console.ResetColor();
        System.Console.WriteLine(message + " | EXCEPTION MSG --> | " + ex.Message);
    }
}
