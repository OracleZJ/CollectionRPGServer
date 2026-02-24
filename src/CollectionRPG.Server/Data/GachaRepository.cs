using Npgsql;

namespace CollectionRPG.Server.Data;

public class GachaRepository : IGachaRepository
{
    private readonly MasterDb _db;

    public GachaRepository(MasterDb db)
    {
        _db = db;
    }

    public async Task<bool> SaveResultAsync(string accountId, IReadOnlyList<int> characterIds)
    {
        await using var conn = await _db.OpenConnectionAsync();

        await using var cmd = new NpgsqlCommand(
            "SELECT fn_save_gacha_result($1, $2)", conn);
        cmd.Parameters.AddWithValue(accountId);
        cmd.Parameters.AddWithValue(characterIds.ToArray());

        var result = await cmd.ExecuteScalarAsync();
        return result is true;
    }

    public async Task LogAsync(string accountId, IReadOnlyList<int> characterIds)
    {
        await using var conn = await _db.OpenConnectionAsync();

        await using var cmd = new NpgsqlCommand(
            "SELECT fn_log_gacha($1, $2)", conn);
        cmd.Parameters.AddWithValue(accountId);
        cmd.Parameters.AddWithValue(characterIds.ToArray());

        await cmd.ExecuteNonQueryAsync();
    }
}
