using MessagePack;
using Orleans;

namespace CollectionRPG.Shared.Packets
{
    [MessagePackObject]
    [GenerateSerializer]
    public class GachaNakResponse
    {
        [Key(0)]
        [Id(0)]
        public string Message { get; set; } = string.Empty;
    }
}
