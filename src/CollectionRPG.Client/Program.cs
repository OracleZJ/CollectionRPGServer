using System.Net.Sockets;
using CollectionRPG.Shared;
using CollectionRPG.Shared.Packets;
using CollectionRPG.Shared.Serialization;

Console.WriteLine("CollectionRPG Test Client");
Console.WriteLine("Connecting to localhost:7000...");

using var tcpClient = new TcpClient();

try
{
    await tcpClient.ConnectAsync("127.0.0.1", 7000);
    Console.WriteLine("Connected!");

    var stream = tcpClient.GetStream();

    // Send login request
    var loginRequest = new LoginRequest
    {
        UserId = "testuser",
        Password = "testpass"
    };

    Console.WriteLine($"Sending Login request (UserId: {loginRequest.UserId})...");
    var loginPacket = PacketSerializer.Serialize(PacketId.Login, loginRequest);
    await stream.WriteAsync(loginPacket);
    await stream.FlushAsync();

    // Read login response
    var loginResponse = await ReadResponseAsync<LoginResponse>(stream);
    Console.WriteLine($"Login Response - Success: {loginResponse.Success}, IsNewUser: {loginResponse.IsNewUser}, Message: {loginResponse.Message}");

    // If new user, create account first
    if (loginResponse.IsNewUser)
    {
        var createRequest = new CreateAccountRequest
        {
            UserId = loginRequest.UserId,
            Password = loginRequest.Password,
            MidnightTermAgreed = true
        };

        Console.WriteLine("New user detected. Sending CreateAccount request...");
        var createPacket = PacketSerializer.Serialize(PacketId.CreateAccountRequest, createRequest);
        await stream.WriteAsync(createPacket);
        await stream.FlushAsync();

        var createResponse = await ReadResponseAsync<CreateAccountResponse>(stream);
        Console.WriteLine($"CreateAccount Response - Success: {createResponse.Success}, Message: {createResponse.Message}");

        if (!createResponse.Success)
        {
            Console.WriteLine("Account creation failed. Exiting.");
            return;
        }

        // Re-login after account creation
        Console.WriteLine("Re-sending Login request after account creation...");
        await stream.WriteAsync(loginPacket);
        await stream.FlushAsync();

        loginResponse = await ReadResponseAsync<LoginResponse>(stream);
        Console.WriteLine($"Login Response - Success: {loginResponse.Success}, Message: {loginResponse.Message}");

        if (!loginResponse.Success)
        {
            Console.WriteLine("Login failed after account creation. Exiting.");
            return;
        }
    }

    // Send gacha single (1회)
    var singleRequest = new GachaSingleRequest { UserId = loginRequest.UserId };
    Console.WriteLine("Sending Gacha Single (1회) request...");
    await stream.WriteAsync(PacketSerializer.Serialize(PacketId.GachaSingleRequest, singleRequest));
    await stream.FlushAsync();

    var singleResponse = await ReadResponseAsync<GachaSingleResponse>(stream);
    Console.WriteLine($"Gacha Single Response - Success: {singleResponse.Success}, UniqueId: {singleResponse.UniqueId}, Message: {singleResponse.Message}");

    // Send gacha multi (10회)
    var multiRequest = new GachaMultiRequest { UserId = loginRequest.UserId };
    Console.WriteLine("Sending Gacha Multi (10회) request...");
    await stream.WriteAsync(PacketSerializer.Serialize(PacketId.GachaMultiRequest, multiRequest));
    await stream.FlushAsync();

    var multiResponse = await ReadResponseAsync<GachaMultiResponse>(stream);
    Console.WriteLine($"Gacha Multi Response - Success: {multiResponse.Success}, Message: {multiResponse.Message}");
    Console.WriteLine($"  UniqueIds: {string.Join(", ", multiResponse.UniqueIds)}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

Console.WriteLine("Press any key to exit...");
Console.ReadKey();

static async Task<T> ReadResponseAsync<T>(NetworkStream stream)
{
    // Read length prefix (4 bytes)
    var lengthBuffer = new byte[PacketSerializer.LengthPrefixSize];
    await ReadExactAsync(stream, lengthBuffer, 0, PacketSerializer.LengthPrefixSize);

    int packetLength = PacketSerializer.ReadLength(lengthBuffer, 0);

    // Read packet ID + payload
    var packetBuffer = new byte[packetLength];
    await ReadExactAsync(stream, packetBuffer, 0, packetLength);

    var packetId = PacketSerializer.ReadPacketId(packetBuffer, 0);
    Console.WriteLine($"  Received packet ID: {packetId}");

    var payload = new byte[packetLength - PacketSerializer.PacketIdSize];
    Buffer.BlockCopy(packetBuffer, PacketSerializer.PacketIdSize, payload, 0, payload.Length);

    return PacketSerializer.Deserialize<T>(payload);
}

static async Task ReadExactAsync(NetworkStream stream, byte[] buffer, int offset, int count)
{
    int totalRead = 0;
    while (totalRead < count)
    {
        int read = await stream.ReadAsync(buffer, offset + totalRead, count - totalRead);
        if (read == 0)
            throw new IOException("Connection closed by server.");
        totalRead += read;
    }
}
