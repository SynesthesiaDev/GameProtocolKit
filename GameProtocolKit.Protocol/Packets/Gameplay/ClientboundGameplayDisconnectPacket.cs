using Codon.Binary;

namespace GameProtocolKit.Protocol.Packets.Gameplay;

public record ClientboundGameplayDisconnectPacket(string Reason) : IPacket
{
    public static readonly IBinaryCodec<ClientboundGameplayDisconnectPacket> CODEC = BinaryCodecs.For<ClientboundGameplayDisconnectPacket>()
        .Field(BinaryCodecs.String(256), p => p.Reason)
        .Build(reason => new ClientboundGameplayDisconnectPacket(reason));

    public static readonly ProtocolSerializer<ClientboundGameplayDisconnectPacket> SERIALIZER = Serializers.FromCodec(CODEC);
}
