using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace SalesApi.Infrastructure.Messaging;

public sealed class RabbitMqConnection : IDisposable
{
    private readonly RabbitMqSettings _settings;
    private readonly ILogger<RabbitMqConnection> _logger;
    private readonly object _lock = new();
    private IConnection? _connection;

    public RabbitMqConnection(IOptions<RabbitMqSettings> settings, ILogger<RabbitMqConnection> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public IConnection GetOrCreate()
    {
        if (_connection is { IsOpen: true }) return _connection;
        lock (_lock)
        {
            if (_connection is { IsOpen: true }) return _connection;
            var factory = new ConnectionFactory
            {
                HostName = _settings.Host,
                Port = _settings.Port,
                UserName = _settings.UserName,
                Password = _settings.Password,
                VirtualHost = _settings.VirtualHost,
                AutomaticRecoveryEnabled = true
            };
            _connection?.Dispose();
            _connection = factory.CreateConnection("SalesApi.Publisher");
            _logger.LogInformation("Conexão RabbitMQ estabelecida.");
            return _connection;
        }
    }

    public void Dispose()
    {
        try { _connection?.Close(); } catch { /* ignore */ }
        _connection?.Dispose();
    }
}
