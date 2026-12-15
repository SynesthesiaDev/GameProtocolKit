using Codon.Binary;

namespace GameProtocolKit.Protocol.Packets.Handshake;

public record ClientboundHandshakeResponsePacket(int ServerProtocolVersion, int GameProtocolVersion) : IPacket
{
    public static readonly IBinaryCodec<ClientboundHandshakeResponsePacket> CODEC = BinaryCodecs.For<ClientboundHandshakeResponsePacket>()
        .Field(BinaryCodecs.VAR_INT, p => p.ServerProtocolVersion)
        .Field(BinaryCodecs.VAR_INT, p => p.GameProtocolVersion)
        .Build((serverVersion, gameVersion) => new ClientboundHandshakeResponsePacket(serverVersion, gameVersion));

    public static readonly ProtocolSerializer<ClientboundHandshakeResponsePacket> SERIALIZER = Serializers.FromCodec(CODEC);
}
