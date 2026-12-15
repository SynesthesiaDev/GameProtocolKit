using GameProtocolKit.Protocol.Packets.Gameplay;
using GameProtocolKit.Protocol.Packets.Handshake;

namespace GameProtocolKit.Protocol.Handlers;

public class ServerboundPacketRegistry : PacketRegistry
{
    public ServerboundPacketRegistry(ILoggerProxy logger, ProtocolSide side) : base(logger, side)
    {
        Register(ServerboundHandshakeRequestPacket.SERIALIZER, ConnectionPhase.Handshake);

        Register(ServerboundKeepAliveResponse.SERIALIZER, ConnectionPhase.Gameplay);
    }
}
