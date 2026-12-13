using GameProtocolKit.Protocol.Packets.Handshake;

namespace GameProtocolKit.Protocol.Handlers;

public class ServerboundPacketRegistry : PacketRegistry
{
    public ServerboundPacketRegistry(Action<string> logFunction, ProtocolSide side) : base(logFunction, side)
    {
        Register(ServerboundHandshakeRequestPacket.SERIALIZER);
    }
}
