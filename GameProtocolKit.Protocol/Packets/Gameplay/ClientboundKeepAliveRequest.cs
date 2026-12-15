using Codon.Binary;

namespace GameProtocolKit.Protocol.Packets.Gameplay;

public record ClientboundKeepAliveRequest(int Sequence) : IPacket
{
    public static readonly IBinaryCodec<ClientboundKeepAliveRequest> BINARY_CODEC = BinaryCodecs.For<ClientboundKeepAliveRequest>()
        .Field(BinaryCodecs.INT, c => c.Sequence)
        .Build((sequence) => new ClientboundKeepAliveRequest(sequence));

    public static readonly ProtocolSerializer<ClientboundKeepAliveRequest> SERIALIZER = Serializers.FromCodec(BINARY_CODEC);

}
