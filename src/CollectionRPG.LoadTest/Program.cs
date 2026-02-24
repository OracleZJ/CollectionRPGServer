using System.Diagnostics;
using CollectionRPG.LoadTest;

const int ClientCount     = 20;
const int SinglePullCount = 100;
const int MultiPullCount  = 20;

Console.WriteLine($"=== CollectionRPG Load Test ===");
Console.WriteLine($"Clients: {ClientCount}  |  Single: {SinglePullCount}회  |  Multi: {MultiPullCount}회");
Console.WriteLine($"Delay per pull: 100~500ms (random)");
Console.WriteLine();

var sw    = Stopwatch.StartNew();
var tasks = Enumerable.Range(1, ClientCount)
    .Select(i => LoadTestClient.RunAsync($"loadtest_{i:D2}", SinglePullCount, MultiPullCount))
    .ToArray();

var results = await Task.WhenAll(tasks);
sw.Stop();

Console.WriteLine($"\n=== Results ({sw.Elapsed.TotalSeconds:F2}s) ===");
foreach (var r in results.OrderBy(r => r.UserId))
{
    string status = r.Errors > 0 ? "[ERR]" : "     ";
    Console.WriteLine(
        $"{status} [{r.UserId}]  " +
        $"Single OK={r.SingleOk,3} Fail={r.SingleFail,2}  |  " +
        $"Multi OK={r.MultiOk,2} Fail={r.MultiFail,2}  |  " +
        $"Errors={r.Errors}");
}

int totalSingleOk   = results.Sum(r => r.SingleOk);
int totalMultiOk    = results.Sum(r => r.MultiOk);
int totalFails      = results.Sum(r => r.SingleFail + r.MultiFail);
int totalErrors     = results.Sum(r => r.Errors);

Console.WriteLine();
Console.WriteLine($"Single  : {totalSingleOk,5} / {ClientCount * SinglePullCount}");
Console.WriteLine($"Multi   : {totalMultiOk,5} / {ClientCount * MultiPullCount}");
Console.WriteLine($"Fails   : {totalFails}");
Console.WriteLine($"Errors  : {totalErrors}");
Console.WriteLine();
Console.WriteLine("Press any key to exit...");
Console.ReadKey();
