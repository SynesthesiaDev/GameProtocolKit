namespace GameProtocolKit.Protocol.Handlers;

internal interface IPacketEntry
{
    void Handle(object packet)
    {
        Handle(packet, default(PacketContext));
    }

    void Handle(object packet, PacketContext context);

    object Serializer { get; }
}
