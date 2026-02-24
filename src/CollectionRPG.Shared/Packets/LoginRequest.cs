using MessagePack;
using Orleans;

namespace CollectionRPG.Shared.Packets
{
    [MessagePackObject]
    [GenerateSerializer]
    public class LoginRequest
    {
        [Key(0)]
        [Id(0)]
        public string UserId { get; set; } = string.Empty;

        [Key(1)]
        [Id(1)]
        public string Password { get; set; } = string.Empty;
    }
}
