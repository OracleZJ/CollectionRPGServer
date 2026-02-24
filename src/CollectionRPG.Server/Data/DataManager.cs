using Microsoft.Extensions.Logging;
using Npgsql;

namespace CollectionRPG.Server.Data;

public record GachaItem(int UniqueId, string Name, int Grade, int AppearanceRate);

public class DataManager
{
    private readonly GameDb _db;
    private readonly ILogger<DataManager> _logger;
    private IReadOnlyList<GachaItem> _gachaItems = [];

    public IReadOnlyList<GachaItem> GachaItems => _gachaItems;

    public DataManager(GameDb db, ILogger<DataManager> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task LoadAsync()
    {
        _gachaItems = await LoadGachaItemsAsync();
        _logger.LogInformation("DataManager: loaded {Count} gacha items", _gachaItems.Count);
    }

    private async Task<IReadOnlyList<GachaItem>> LoadGachaItemsAsync()
    {
        await using var conn = await _db.OpenConnectionAsync();

        await using var cmd = new NpgsqlCommand("SELECT * FROM fn_get_all_gacha()", conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        var items = new List<GachaItem>();
        while (await reader.ReadAsync())
        {
            items.Add(new GachaItem(
                UniqueId:       reader.GetInt32(0),
                Name:           reader.GetString(1),
                Grade:          reader.GetInt32(2),
                AppearanceRate: reader.GetInt32(3)
            ));
        }
        return items;
    }
}
