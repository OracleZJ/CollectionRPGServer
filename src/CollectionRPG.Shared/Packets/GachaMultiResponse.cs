using System.Collections.Generic;
using MessagePack;
using Orleans;

namespace CollectionRPG.Shared.Packets
{
    [MessagePackObject]
    [GenerateSerializer]
    public class GachaMultiResponse : INakResponse
    {
        [Key(0)]
        [Id(0)]
        public bool Success { get; set; }

        [Key(1)]
        [Id(1)]
        public string Message { get; set; } = string.Empty;

        [Key(2)]
        [Id(2)]
        public List<int> UniqueIds { get; set; } = new();
    }
}
