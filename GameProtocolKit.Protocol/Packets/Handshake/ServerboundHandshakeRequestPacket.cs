using Codon.Binary;

namespace GameProtocolKit.Protocol.Packets.Handshake;

public record ServerboundHandshakeRequestPacket(int ClientProtocolVersion) : IPacket
{
    public static readonly IBinaryCodec<ServerboundHandshakeRequestPacket> CODEC = BinaryCodecs.For<ServerboundHandshakeRequestPacket>()
        .Field(BinaryCodecs.VAR_INT, p => p.ClientProtocolVersion)
        .Build(pv => new ServerboundHandshakeRequestPacket(pv));

    public static readonly ProtocolSerializer<ServerboundHandshakeRequestPacket> SERIALIZER = Serializers.FromCodec(CODEC);
}
