using Faster.Map.Core;

namespace GameProtocolKit.Protocol.Extensions;

public static class BlitzMapExtensions
{
    public static TV GetOrThrow<TK, TV>(this BlitzMap<TK, TV> map, TK key)
    {
        return map.Get(key, out var value) ? value : throw new KeyNotFoundException($"Key {key} was not found in BlitzMap");
    }
}
