using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;

namespace CollectionRPG.Server.Network;

public class TcpGameServer
{
    private readonly int _port;
    private readonly IGrainFactory _grainFactory;
    private readonly ILogger<TcpGameServer> _logger;
    private TcpListener? _listener;
    private CancellationTokenSource? _cts;

    public TcpGameServer(int port, IGrainFactory grainFactory, ILogger<TcpGameServer> logger)
    {
        _port = port;
        _grainFactory = grainFactory;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _listener = new TcpListener(IPAddress.Any, _port);
        _listener.Start();

        _logger.LogInformation("TCP Game Server listening on port {Port}", _port);

        try
        {
            while (!_cts.Token.IsCancellationRequested)
            {
                var tcpClient = await _listener.AcceptTcpClientAsync(_cts.Token);
                _logger.LogInformation("Client connected: {RemoteEndPoint}", tcpClient.Client.RemoteEndPoint);

                var session = new ClientSession(tcpClient, _grainFactory, _logger);
                _ = session.ProcessAsync(_cts.Token);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("TCP Game Server shutting down.");
        }
        finally
        {
            _listener.Stop();
        }
    }
}
