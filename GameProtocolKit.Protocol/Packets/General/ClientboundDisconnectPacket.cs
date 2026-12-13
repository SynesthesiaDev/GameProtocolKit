using Codon.Binary;

namespace GameProtocolKit.Protocol.Packets.General;

public record ClientboundDisconnectPacket(string Reason) : IPacket
{
    public static readonly IBinaryCodec<ClientboundDisconnectPacket> CODEC = BinaryCodecs.For<ClientboundDisconnectPacket>()
        .Field(BinaryCodecs.String(256), p => p.Reason)
        .Build(reason => new ClientboundDisconnectPacket(reason));

    public static readonly ProtocolSerializer<ClientboundDisconnectPacket> SERIALIZER = Serializers.FromCodec(CODEC);
}
