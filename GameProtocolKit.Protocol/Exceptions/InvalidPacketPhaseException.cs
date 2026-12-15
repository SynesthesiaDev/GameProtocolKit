using Synesthesia.Utils.Extensions;

namespace GameProtocolKit.Protocol.Exceptions;

public class InvalidPacketPhaseException(Type packetType, ConnectionPhase packetPhase, ConnectionPhase currentPhase) : Exception
{
    public override string Message => $"Received packet ({packetType.Name}) during invalid connection phase. Packet is allowed in phase {packetPhase.GetDisplayNameAttribute()} but current phase is {currentPhase.GetDisplayNameAttribute()}";
}
