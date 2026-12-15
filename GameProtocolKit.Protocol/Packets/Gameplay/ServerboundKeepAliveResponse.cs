using Codon.Binary;

namespace GameProtocolKit.Protocol.Packets.Gameplay;

public record ServerboundKeepAliveResponse(int Sequence) : IPacket
{
    public static readonly IBinaryCodec<ServerboundKeepAliveResponse> BINARY_CODEC = BinaryCodecs.For<ServerboundKeepAliveResponse>()
        .Field(BinaryCodecs.INT, c => c.Sequence)
        .Build((sequence) => new ServerboundKeepAliveResponse(sequence));

    public static readonly ProtocolSerializer<ServerboundKeepAliveResponse> SERIALIZER = Serializers.FromCodec(BINARY_CODEC);

}
