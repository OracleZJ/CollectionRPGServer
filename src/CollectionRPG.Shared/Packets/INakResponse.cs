namespace CollectionRPG.Shared.Packets;

public interface INakResponse
{
    bool   Success { get; }
    string Message { get; }
}
