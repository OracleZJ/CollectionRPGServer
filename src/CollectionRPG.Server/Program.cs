using CollectionRPG.Server.Data;
using CollectionRPG.Server.Network;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using OrleansDashboard;

const string MasterDbConnectionString =
    "Host=localhost;Port=5432;Database=masterdb;Username=user;Password=wjlee";
const string GameDbConnectionString =
    "Host=localhost;Port=5432;Database=gamedb;Username=user;Password=wjlee";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(new MasterDb(NpgsqlDataSource.Create(MasterDbConnectionString)));
builder.Services.AddSingleton(new GameDb(NpgsqlDataSource.Create(GameDbConnectionString)));
builder.Services.AddSingleton<IAccountRepository, AccountRepository>();
builder.Services.AddSingleton<IGachaRepository, GachaRepository>();
builder.Services.AddSingleton<DataManager>();
builder.Services.AddControllers();

builder.UseOrleans(siloBuilder =>
{
    siloBuilder
        .UseLocalhostClustering(siloPort: 11111, gatewayPort: 30000)
        .AddMemoryGrainStorage("Default")
        .UseDashboard(o => o.Port = 8080);
});

var app = builder.Build();

app.UseOrleansDashboard();
app.MapControllers();

var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Program");

var dataManager = app.Services.GetRequiredService<DataManager>();
await dataManager.LoadAsync();

var grainFactory = app.Services.GetRequiredService<IGrainFactory>();
var tcpLogger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger<TcpGameServer>();
var tcpServer = new TcpGameServer(7000, grainFactory, tcpLogger);

var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

_ = tcpServer.StartAsync(cts.Token);

logger.LogInformation("Server is running. Press Ctrl+C to stop. Dashboard: http://localhost:8080");

await app.RunAsync(cts.Token);
