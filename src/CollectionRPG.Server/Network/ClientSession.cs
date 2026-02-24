using System.Linq.Expressions;
using System.Net.Sockets;
using System.Reflection;
using CollectionRPG.Server.GrainInterfaces;
using CollectionRPG.Shared;
using CollectionRPG.Shared.Packets;
using CollectionRPG.Shared.Serialization;
using Microsoft.Extensions.Logging;

namespace CollectionRPG.Server.Network;

public class ClientSession
{
    // static 생성자에서 1회 컴파일 — 이후 호출은 순수 델리게이트 속도
    private static readonly Dictionary<PacketId,
        (Func<byte[], object>                      deserialize,
         Func<object, string>                      getUserId,
         Func<IAccountGrain, object, Task<object>> invoke,
         PacketId responseId,
         PacketId nakId)> _handlers;

    static ClientSession()
    {
        _handlers = new Dictionary<PacketId,
            (Func<byte[], object>,
             Func<object, string>,
             Func<IAccountGrain, object, Task<object>>,
             PacketId, PacketId)>();

        foreach (var method in typeof(IAccountGrain).GetMethods())
        {
            var attr = method.GetCustomAttribute<PacketMappingAttribute>();
            if (attr is null) continue;

            var requestType = method.GetParameters()[0].ParameterType;

            // 1. PacketSerializer.Deserialize<TRequest>(payload) 컴파일
            var payloadParam  = Expression.Parameter(typeof(byte[]), "payload");
            var deserializeFn = Expression.Lambda<Func<byte[], object>>(
                Expression.Convert(
                    Expression.Call(
                        typeof(PacketSerializer)
                            .GetMethod(nameof(PacketSerializer.Deserialize))!
                            .MakeGenericMethod(requestType),
                        payloadParam),
                    typeof(object)),
                payloadParam).Compile();

            // 2. request.UserId getter 컴파일 — GetProperty 는 여기서 딱 1회만 호출
            var reqExpr     = Expression.Parameter(typeof(object), "req");
            var getUserIdFn = Expression.Lambda<Func<object, string>>(
                Expression.Property(
                    Expression.Convert(reqExpr, requestType),
                    requestType.GetProperty("UserId")!),
                reqExpr).Compile();

            // 3. grain.Method(request) -> Task<object> 컴파일
            var grainParam = Expression.Parameter(typeof(IAccountGrain), "grain");
            var reqParam   = Expression.Parameter(typeof(object), "req");
            var invokeFn   = Expression.Lambda<Func<IAccountGrain, object, Task<object>>>(
                Expression.Call(
                    typeof(ClientSession)
                        .GetMethod(nameof(WrapTask), BindingFlags.Static | BindingFlags.NonPublic)!
                        .MakeGenericMethod(method.ReturnType.GetGenericArguments()[0]),
                    Expression.Call(grainParam, method,
                        Expression.Convert(reqParam, requestType))),
                grainParam, reqParam).Compile();

            _handlers[attr.RequestId] = (deserializeFn, getUserIdFn, invokeFn, attr.ResponseId, attr.NakId);
        }
    }

    private static async Task<object> WrapTask<T>(Task<T> task) => (await task)!;

    // ────────────────────────────────────────────────

    private readonly TcpClient     _tcpClient;
    private readonly IGrainFactory _grainFactory;
    private readonly ILogger       _logger;
    private readonly NetworkStream _stream;

    public ClientSession(TcpClient tcpClient, IGrainFactory grainFactory, ILogger logger)
    {
        _tcpClient    = tcpClient;
        _grainFactory = grainFactory;
        _logger       = logger;
        _stream       = tcpClient.GetStream();
    }

    public async Task ProcessAsync(CancellationToken cancellationToken)
    {
        try
        {
            var headerBuffer = new byte[PacketSerializer.HeaderSize];

            while (!cancellationToken.IsCancellationRequested && _tcpClient.Connected)
            {
                // Read length prefix (4 bytes)
                if (!await ReadExactAsync(headerBuffer, 0, PacketSerializer.LengthPrefixSize, cancellationToken))
                    break;

                int packetLength = PacketSerializer.ReadLength(headerBuffer, 0);
                if (packetLength < PacketSerializer.PacketIdSize || packetLength > 1024 * 1024)
                {
                    _logger.LogWarning("Invalid packet length: {Length}", packetLength);
                    break;
                }

                // Read packet ID + payload
                var packetBuffer = new byte[packetLength];
                if (!await ReadExactAsync(packetBuffer, 0, packetLength, cancellationToken))
                    break;

                var packetId = PacketSerializer.ReadPacketId(packetBuffer, 0);
                var payload  = new byte[packetLength - PacketSerializer.PacketIdSize];
                Buffer.BlockCopy(packetBuffer, PacketSerializer.PacketIdSize, payload, 0, payload.Length);

                await HandlePacketAsync(packetId, payload, cancellationToken);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Error processing client session");
        }
        finally
        {
            _logger.LogInformation("Client disconnected: {RemoteEndPoint}", _tcpClient.Client.RemoteEndPoint);
            _tcpClient.Close();
        }
    }

    private async Task HandlePacketAsync(PacketId packetId, byte[] payload, CancellationToken ct)
    {
        _logger.LogInformation("Received packet: {PacketId}", packetId);

        if (!_handlers.TryGetValue(packetId, out var entry))
        {
            _logger.LogWarning("Unknown packet ID: {PacketId}", packetId);
            return;
        }

        var (deserialize, getUserId, invoke, responseId, nakId) = entry;

        var request  = deserialize(payload);
        var userId   = getUserId(request);
        var grain    = _grainFactory.GetGrain<IAccountGrain>(userId);
        var response = await invoke(grain, request);

        if (nakId != default && response is INakResponse nak && !nak.Success)
            await SendPacketAsync(nakId, new GachaNakResponse { Message = nak.Message }, ct);
        else
            await SendPacketAsync(responseId, response, ct);
    }

    private async Task SendPacketAsync<T>(PacketId packetId, T packet, CancellationToken ct)
    {
        var data = PacketSerializer.Serialize(packetId, packet);
        await _stream.WriteAsync(data, ct);
        await _stream.FlushAsync(ct);
    }

    private async Task<bool> ReadExactAsync(byte[] buffer, int offset, int count, CancellationToken ct)
    {
        int totalRead = 0;
        while (totalRead < count)
        {
            int read = await _stream.ReadAsync(buffer, offset + totalRead, count - totalRead, ct);
            if (read == 0) 
                return false;
            totalRead += read;
        }
        return true;
    }
}
