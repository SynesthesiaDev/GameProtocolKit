namespace GameProtocolKit.Protocol;

public interface ILoggerProxy
{
    void Verbose(string message);
    void Debug(string message);
    void Info(string message);
    void Warning(string message);
    void Error(string message);
    void Exception(Exception exception);
}
