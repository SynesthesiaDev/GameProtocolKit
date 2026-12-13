using GameProtocolKit.Protocol.Packets.General;
using GameProtocolKit.Protocol.Packets.Handshake;

namespace GameProtocolKit.Protocol.Handlers;

public class ClientboundPacketRegistry : PacketRegistry
{
    public ClientboundPacketRegistry(Action<string> logFunction, ProtocolSide side): base(logFunction, side)
    {
        Register(ClientboundHandshakeResponsePacket.SERIALIZER);
        Register(ClientboundDisconnectPacket.SERIALIZER);
    }
}
