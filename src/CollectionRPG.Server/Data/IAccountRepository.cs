using CollectionRPG.Shared.Packets;

namespace CollectionRPG.Server.Data;

public interface IAccountRepository
{
    Task<bool> SearchAsync(string userId);
    Task<LoginResponse> LoginAsync(string userId, string password);
    Task<CreateAccountResponse> CreateAsync(string userId, string password, bool midnightTerm);
}
