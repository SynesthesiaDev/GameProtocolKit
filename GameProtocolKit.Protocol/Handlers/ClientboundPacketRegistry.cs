using GameProtocolKit.Protocol.Packets.Gameplay;
using GameProtocolKit.Protocol.Packets.Handshake;

namespace GameProtocolKit.Protocol.Handlers;

public class ClientboundPacketRegistry : PacketRegistry
{
    public ClientboundPacketRegistry(ILoggerProxy logger, ProtocolSide side): base(logger, side)
    {
        Register(ClientboundHandshakeResponsePacket.SERIALIZER, ConnectionPhase.Handshake);
        Register(ClientboundHandshakeDisconnectPacket.SERIALIZER, ConnectionPhase.Handshake);

        Register(ClientboundKeepAliveRequest.SERIALIZER, ConnectionPhase.Gameplay);
        Register(ClientboundGameplayDisconnectPacket.SERIALIZER, ConnectionPhase.Gameplay);
    }
}
