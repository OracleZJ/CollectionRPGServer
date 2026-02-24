using Npgsql;

namespace CollectionRPG.Server.Data;

/// <summary>masterdb 커넥션 풀 소유자 (계정 데이터)</summary>
public sealed class MasterDb(NpgsqlDataSource source)
{
    public ValueTask<NpgsqlConnection> OpenConnectionAsync(CancellationToken ct = default)
        => source.OpenConnectionAsync(ct);
}

/// <summary>gamedb 커넥션 풀 소유자 (게임 콘텐츠 데이터)</summary>
public sealed class GameDb(NpgsqlDataSource source)
{
    public ValueTask<NpgsqlConnection> OpenConnectionAsync(CancellationToken ct = default)
        => source.OpenConnectionAsync(ct);
}
