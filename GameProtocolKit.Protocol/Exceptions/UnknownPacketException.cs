using Synesthesia.Utils.Types;

namespace GameProtocolKit.Protocol.Exceptions;

public class UnknownPacketException(IEither<int, Type> packet) : Exception
{
    public override string Message =>
        packet switch
        {
            Left<int, Type> id => $"Unknown packet with id {id.Value}",
            Right<int, Type> type => $"Packet with type {type.Value.Name} is not registered",
            _ => throw new ArgumentOutOfRangeException(nameof(packet), packet, message: null),
        };
}
