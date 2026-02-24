using CollectionRPG.Shared.Packets;
using Npgsql;

namespace CollectionRPG.Server.Data;

public class AccountRepository : IAccountRepository
{
    private readonly MasterDb _db;

    public AccountRepository(MasterDb db)
    {
        _db = db;
    }

    public async Task<bool> SearchAsync(string userId)
    {
        await using var conn = await _db.OpenConnectionAsync();

        await using var cmd = new NpgsqlCommand("SELECT fn_search_account($1)", conn);
        cmd.Parameters.AddWithValue(userId);

        var result = await cmd.ExecuteScalarAsync();
        return result is true;
    }

    public async Task<LoginResponse> LoginAsync(string userId, string password)
    {
        await using var conn = await _db.OpenConnectionAsync();

        await using var cmd = new NpgsqlCommand("SELECT success, message FROM fn_login_account($1, $2)", conn);
        cmd.Parameters.AddWithValue(userId);
        cmd.Parameters.AddWithValue(password);

        await using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();

        return new LoginResponse
        {
            Success = reader.GetBoolean(0),
            Message = reader.GetString(1)
        };
    }

    public async Task<CreateAccountResponse> CreateAsync(string userId, string password, bool midnightTerm)
    {
        await using var conn = await _db.OpenConnectionAsync();

        await using var cmd = new NpgsqlCommand(
            "SELECT success, message FROM fn_create_account($1, $2, $3)", conn);
        cmd.Parameters.AddWithValue(userId);
        cmd.Parameters.AddWithValue(password);
        cmd.Parameters.AddWithValue(midnightTerm);

        await using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();

        return new CreateAccountResponse
        {
            Success = reader.GetBoolean(0),
            Message = reader.GetString(1)
        };
    }
}
