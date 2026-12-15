namespace GameProtocolKit.Protocol;

public static class ProtocolUtils
{
    public static long Now() => DateTimeOffset.Now.ToUnixTimeMilliseconds();
}
