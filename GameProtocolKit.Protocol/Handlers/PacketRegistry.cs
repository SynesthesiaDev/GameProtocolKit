using System.Runtime.CompilerServices;
using Faster.Map.Core;
using GameProtocolKit.Protocol.Exceptions;
using GameProtocolKit.Protocol.Extensions;
using GameProtocolKit.Protocol.Packets;

namespace GameProtocolKit.Protocol.Handlers;

/// <summary>
/// Registry which maps ids and types to packets and holds their respective handlers
/// </summary>
/// <param name="logger"></param>
/// <param name="side"></param>
public class PacketRegistry(ILoggerProxy logger, ProtocolSide side)
{
    private int idCounter;

    public readonly ILoggerProxy Logger = logger;

    private readonly BlitzMap<int, IPacketEntry> idToEntry = new BlitzMap<int, IPacketEntry>();
    private readonly BlitzMap<Type, int> typeToId = new BlitzMap<Type, int>();
    private readonly BlitzMap<Type, ConnectionPhase> typeToPhase = new BlitzMap<Type, ConnectionPhase>();

    /// <summary>
    /// Registers a packet to the packet registry
    /// </summary>
    /// <param name="serializer">The binary serializer used to encode/decode packet</param>
    /// <param name="phase">The connection phase this packet is allowed to be received/sent in</param>
    /// <param name="handler">Handler which handles the packet</param>
    /// <typeparam name="T">Packet type</typeparam>
    public void Register<T>(ProtocolSerializer<T> serializer, ConnectionPhase phase, Action<T, PacketContext>? handler = null) where T : IProtocolObject
    {
        var entry = new PacketEntry<T>(serializer, handler);
        var id = idCounter++;
        idToEntry[id] = entry;
        typeToId[typeof(T)] = id;
        typeToPhase[typeof(T)] = phase;
    }

    /// <summary>
    /// Is the specified packet (T) allowed to be received/sent in current connection phase
    /// </summary>
    /// <param name="currentPhase">The current <see cref="ConnectionPhase"/></param>
    /// <typeparam name="T">Packet type</typeparam>
    /// <returns>If packet is allowed in current connection phase</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsAllowed<T>(ConnectionPhase currentPhase) where T : IPacket
    {
        var type = typeof(T);
        var allowedPhase = typeToPhase.GetOrThrow(type);
        return allowedPhase == currentPhase;
    }

    /// <summary>
    /// Asserts if the specified packet (T) allowed to be received/sent in current connection phase
    /// </summary>
    /// <param name="currentPhase">The current <see cref="ConnectionPhase"/></param>
    /// <typeparam name="T">Packet type</typeparam>
    /// <exception cref="InvalidPacketPhaseException">If packet is not allowed in current connection phase</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AssertPhase<T>(ConnectionPhase currentPhase) where T : IPacket
    {
        var type = typeof(T);
        var packetPhase = typeToPhase.GetOrThrow(type);
        if (!IsAllowed<T>(currentPhase)) throw new InvalidPacketPhaseException(type, packetPhase, currentPhase);
    }

    /// <summary>
    /// Asserts if the specified packet (type) allowed to be received/sent in current connection phase
    /// </summary>
    /// <param name="type">Type of the packet</param>
    /// <param name="currentPhase">The current <see cref="ConnectionPhase"/></param>
    /// <exception cref="InvalidPacketPhaseException">If packet is not allowed in current connection phase</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AssertPhase(Type type, ConnectionPhase currentPhase)
    {
        var packetPhase = typeToPhase.GetOrThrow(type);
        if (packetPhase != currentPhase) throw new InvalidPacketPhaseException(type, packetPhase, currentPhase);
    }

    /// <summary>
    /// Adds a handler for specified packet type.
    ///
    /// It is recommended to have separate handler class with methods that match the
    /// Action signature which then you can pass as lambdas into this method
    /// </summary>
    /// <param name="handler">Handler lambda</param>
    /// <code>
    ///public static void HandleHandshake(ServerboundHandshakeRequestPacket packet, PacketContext context)
    ///{
    ///    var server = context.GetProtocolServer();
    ///    server.Logger.Info($"Received handshake from connection, protocol version: {packet.ClientProtocolVersion}");
    ///}
    ///
    ///ServerboundPacketRegistry.AddHandler&lt;HandleHandshake&gt;(Handlers.HandleHandshake)
    /// </code>
    /// <typeparam name="T">Packet type</typeparam>
    public void AddHandler<T>(Action<T, PacketContext> handler) where T : IPacket
    {
        var a = idToEntry[GetId<T>()] as PacketEntry<T>;
        a?.Handler = handler;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetId<T>() => GetId(typeof(T));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetId(Type type) => typeToId[type];

    public ProtocolSerializer<T> GetSerializer<T>() where T : IProtocolObject => (ProtocolSerializer<T>)idToEntry[typeToId[typeof(T)]].Serializer;

    public IProtocolSerializer GetSerializer(Type type) => (IProtocolSerializer)idToEntry[typeToId[type]].Serializer;

    /// <summary>
    /// Unwraps the packet, asserts the connection phase and handles it via registered handler
    /// </summary>
    /// <param name="wrappedPacket"></param>
    /// <param name="context"></param>
    /// <param name="currentPhase"></param>
    /// <exception cref="InvalidOperationException"></exception>
    public void ProcessPacket(WrappedPacket wrappedPacket, PacketContext context, ConnectionPhase currentPhase)
    {
        if (!idToEntry.Get(wrappedPacket.Id, out var entry)) throw new InvalidOperationException($"Unknown packet with ID '{wrappedPacket.Id}'");

        var packet = ((IProtocolSerializer)entry.Serializer).Read(wrappedPacket.Data);
        Logger.Verbose($"({side.ToString()}) → {packet.GetType().Name}");
        AssertPhase(packet.GetType(), currentPhase);
        entry.Handle(packet, context);
    }

    internal class PacketEntry<T>(ProtocolSerializer<T> serializer, Action<T, PacketContext>? handler) : IPacketEntry where T : IProtocolObject
    {
        public ProtocolSerializer<T> TypedSerializer => serializer;

        public object Serializer => serializer;

        public Action<T, PacketContext>? Handler { get; set; } = handler;

        public void Handle(object packet, PacketContext context) => Handler?.Invoke((T)packet, context);
    }
}
