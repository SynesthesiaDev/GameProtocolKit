using Codon.Binary;

namespace GameProtocolKit.Protocol.Packets.Handshake;

public record ClientboundHandshakeDisconnectPacket(string Reason) : IPacket
{
    public static readonly IBinaryCodec<ClientboundHandshakeDisconnectPacket> CODEC = BinaryCodecs.For<ClientboundHandshakeDisconnectPacket>()
        .Field(BinaryCodecs.String(256), p => p.Reason)
        .Build(reason => new ClientboundHandshakeDisconnectPacket(reason));

    public static readonly ProtocolSerializer<ClientboundHandshakeDisconnectPacket> SERIALIZER = Serializers.FromCodec(CODEC);
}
