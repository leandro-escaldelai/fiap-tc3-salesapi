using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using SalesApi.Domain.Ports;

namespace SalesApi.Infrastructure.Messaging;

public sealed class RabbitMqEventPublisher : IDomainEventPublisher
{
    private readonly RabbitMqConnection _connection;
    private readonly RabbitMqSettings _settings;

    public RabbitMqEventPublisher(RabbitMqConnection connection, IOptions<RabbitMqSettings> settings)
    {
        _connection = connection;
        _settings = settings.Value;
    }

    private sealed record VehicleSoldMessage(Guid VehicleId, Guid SaleId, DateTime OccurredAtUtc);

    public Task PublishVehicleSoldAsync(Guid saleId, Guid vehicleId, DateTime occurredAtUtc, CancellationToken ct = default)
    {
        var connection = _connection.GetOrCreate();
        using var channel = connection.CreateModel();
        channel.ExchangeDeclare(_settings.VehicleSoldExchange, ExchangeType.Fanout, durable: true);

        var payload = JsonSerializer.Serialize(new VehicleSoldMessage(vehicleId, saleId, occurredAtUtc));
        var body = Encoding.UTF8.GetBytes(payload);

        var props = channel.CreateBasicProperties();
        props.Persistent = true;
        props.MessageId = saleId.ToString();
        props.ContentType = "application/json";
        props.Type = "VehicleSold";

        channel.BasicPublish(_settings.VehicleSoldExchange, routingKey: string.Empty, basicProperties: props, body: body);
        return Task.CompletedTask;
    }
}
