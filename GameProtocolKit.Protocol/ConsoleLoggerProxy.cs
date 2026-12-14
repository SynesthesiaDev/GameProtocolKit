namespace GameProtocolKit.Protocol;

public class ConsoleLoggerProxy : ILoggerProxy
{
    public static readonly ConsoleLoggerProxy INSTANCE = new ConsoleLoggerProxy();

    public void Verbose(string message) => Console.WriteLine($"[VERBOSE] {message}");

    public void Debug(string message) => Console.WriteLine($"[DEBUG] {message}");

    public void Info(string message) => Console.WriteLine($"[INFO] {message}");

    public void Warning(string message) => Console.WriteLine($"[WARNING] {message}");

    public void Error(string message)  => Console.WriteLine($"[ERROR] {message}");

    public void Exception(Exception exception) => Console.WriteLine(exception);
}
