using CollectionRPG.Shared;

namespace CollectionRPG.Server.Network;

[AttributeUsage(AttributeTargets.Method)]
public sealed class PacketMappingAttribute(PacketId requestId) : Attribute
{
    public PacketId RequestId  { get; } = requestId;
    public PacketId ResponseId { get; init; }
    public PacketId NakId      { get; init; }
}
