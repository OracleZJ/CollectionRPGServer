using MessagePack;
using Orleans;

namespace CollectionRPG.Shared.Packets
{
    [MessagePackObject]
    [GenerateSerializer]
    public class GachaMultiRequest
    {
        [Key(0)]
        [Id(0)]
        public string UserId { get; set; } = string.Empty;
    }
}
