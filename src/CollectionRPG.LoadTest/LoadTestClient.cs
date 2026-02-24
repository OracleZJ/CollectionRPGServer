using System.Net.Sockets;
using CollectionRPG.Shared;
using CollectionRPG.Shared.Packets;
using CollectionRPG.Shared.Serialization;

namespace CollectionRPG.LoadTest;

public record ClientResult(
    string UserId,
    int SingleOk, int SingleFail,
    int MultiOk,  int MultiFail,
    int Errors);

public static class LoadTestClient
{
    private const string Host     = "127.0.0.1";
    private const int    Port     = 7000;
    private const string Password = "testpass";

    private static readonly Random _rng = Random.Shared;

    public static async Task<ClientResult> RunAsync(
        string userId, int singlePullCount, int multiPullCount)
    {
        int singleOk = 0, singleFail = 0;
        int multiOk  = 0, multiFail  = 0;
        int errors   = 0;

        try
        {
            using var tcp = new TcpClient();
            await tcp.ConnectAsync(Host, Port);
            var stream = tcp.GetStream();

            if (!await LoginAsync(stream, userId))
            {
                return new ClientResult(userId, 0, 0, 0, 0, 1);
            }

            // 1회 뽑기 × singlePullCount
            for (int i = 0; i < singlePullCount; i++)
            {
                var (packetId, _) = await SendAndReceiveAsync(
                    stream, PacketId.GachaSingleRequest,
                    new GachaSingleRequest { UserId = userId });

                if (packetId == PacketId.GachaSingleResponse) singleOk++;
                else                                          singleFail++;

                await Task.Delay(_rng.Next(100, 501));
            }

            // 10회 뽑기 × multiPullCount
            for (int i = 0; i < multiPullCount; i++)
            {
                var (packetId, _) = await SendAndReceiveAsync(
                    stream, PacketId.GachaMultiRequest,
                    new GachaMultiRequest { UserId = userId });

                if (packetId == PacketId.GachaMultiResponse) multiOk++;
                else                                         multiFail++;

                await Task.Delay(_rng.Next(100, 501));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[{userId}] Exception: {ex.Message}");
            errors++;
        }

        return new ClientResult(userId, singleOk, singleFail, multiOk, multiFail, errors);
    }

    // === 로그인 (신규 계정이면 생성 후 재로그인) ===========================================

    private static async Task<bool> LoginAsync(NetworkStream stream, string userId)
    {
        var loginRequest = new LoginRequest { UserId = userId, Password = Password };

        var (_, loginPayload) = await SendAndReceiveAsync(stream, PacketId.Login, loginRequest);
        var loginResponse = PacketSerializer.Deserialize<LoginResponse>(loginPayload);

        if (!loginResponse.IsNewUser)
            return loginResponse.Success;

        // 신규: 계정 생성
        var createRequest = new CreateAccountRequest
        {
            UserId             = userId,
            Password           = Password,
            MidnightTermAgreed = true
        };
        var (_, createPayload) = await SendAndReceiveAsync(
            stream, PacketId.CreateAccountRequest, createRequest);
        var createResponse = PacketSerializer.Deserialize<CreateAccountResponse>(createPayload);

        if (!createResponse.Success) return false;

        // 재로그인
        var (_, rePayload) = await SendAndReceiveAsync(stream, PacketId.Login, loginRequest);
        var reResponse = PacketSerializer.Deserialize<LoginResponse>(rePayload);
        return reResponse.Success;
    }

    // === 패킷 송수신 헬퍼 ===================================================================

    private static async Task<(PacketId packetId, byte[] payload)> SendAndReceiveAsync<T>(
        NetworkStream stream, PacketId requestId, T request)
    {
        var data = PacketSerializer.Serialize(requestId, request);
        await stream.WriteAsync(data);
        await stream.FlushAsync();
        return await ReadRawPacketAsync(stream);
    }

    private static async Task<(PacketId packetId, byte[] payload)> ReadRawPacketAsync(
        NetworkStream stream)
    {
        var lengthBuf = new byte[PacketSerializer.LengthPrefixSize];
        await ReadExactAsync(stream, lengthBuf, PacketSerializer.LengthPrefixSize);

        int length    = PacketSerializer.ReadLength(lengthBuf, 0);
        var packetBuf = new byte[length];
        await ReadExactAsync(stream, packetBuf, length);

        var packetId = PacketSerializer.ReadPacketId(packetBuf, 0);
        var payload  = new byte[length - PacketSerializer.PacketIdSize];
        Buffer.BlockCopy(packetBuf, PacketSerializer.PacketIdSize, payload, 0, payload.Length);

        return (packetId, payload);
    }

    private static async Task ReadExactAsync(NetworkStream stream, byte[] buffer, int count)
    {
        int total = 0;
        while (total < count)
        {
            int read = await stream.ReadAsync(buffer, total, count - total);
            if (read == 0) throw new IOException("Connection closed by server.");
            total += read;
        }
    }
}
