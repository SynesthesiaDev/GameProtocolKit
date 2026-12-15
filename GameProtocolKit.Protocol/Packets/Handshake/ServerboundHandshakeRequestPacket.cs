using Codon.Binary;

namespace GameProtocolKit.Protocol.Packets.Handshake;

public record ServerboundHandshakeRequestPacket(int ProtocolKitVersion, int GameProtocolVersion) : IPacket
{
    public static readonly IBinaryCodec<ServerboundHandshakeRequestPacket> CODEC = BinaryCodecs.For<ServerboundHandshakeRequestPacket>()
        .Field(BinaryCodecs.VAR_INT, p => p.ProtocolKitVersion)
        .Field(BinaryCodecs.VAR_INT, p => p.GameProtocolVersion)
        .Build((serverVersion, gameVersion) => new ServerboundHandshakeRequestPacket(serverVersion, gameVersion));

    public static readonly ProtocolSerializer<ServerboundHandshakeRequestPacket> SERIALIZER = Serializers.FromCodec(CODEC);
}
