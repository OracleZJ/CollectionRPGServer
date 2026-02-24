using MessagePack;
using Orleans;

namespace CollectionRPG.Shared.Packets
{
    [MessagePackObject]
    [GenerateSerializer]
    public class CreateAccountResponse
    {
        [Key(0)]
        [Id(0)]
        public bool Success { get; set; }

        [Key(1)]
        [Id(1)]
        public string Message { get; set; } = string.Empty;
    }
}
