using CollectionRPG.Server.Network;
using CollectionRPG.Shared;
using CollectionRPG.Shared.Packets;
using Orleans;

namespace CollectionRPG.Server.GrainInterfaces;

public interface IAccountGrain : IGrainWithStringKey
{
    [PacketMapping(PacketId.Login, ResponseId = PacketId.Login)]
    Task<LoginResponse> Login(LoginRequest request);

    [PacketMapping(PacketId.CreateAccountRequest, ResponseId = PacketId.CreateAccountResponse)]
    Task<CreateAccountResponse> CreateAccount(CreateAccountRequest request);

    [PacketMapping(PacketId.GachaSingleRequest,
        ResponseId = PacketId.GachaSingleResponse,
        NakId      = PacketId.GachaNakResponse)]
    Task<GachaSingleResponse> PullGachaSingle(GachaSingleRequest request);

    [PacketMapping(PacketId.GachaMultiRequest,
        ResponseId = PacketId.GachaMultiResponse,
        NakId      = PacketId.GachaNakResponse)]
    Task<GachaMultiResponse> PullGachaMulti(GachaMultiRequest request);
}
