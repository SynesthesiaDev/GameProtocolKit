using Codon.Binary;

namespace GameProtocolKit.Protocol.Packets.Handshake;

public record ClientboundHandshakeResponsePacket(int ServerProtocolVersion) : IPacket
{
    public static readonly IBinaryCodec<ClientboundHandshakeResponsePacket> CODEC = BinaryCodecs.For<ClientboundHandshakeResponsePacket>()
        .Field(BinaryCodecs.VAR_INT, p => p.ServerProtocolVersion)
        .Build((version) => new ClientboundHandshakeResponsePacket(version));

    public static readonly ProtocolSerializer<ClientboundHandshakeResponsePacket> SERIALIZER = Serializers.FromCodec(CODEC);
}
