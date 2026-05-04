namespace SalesApi.Domain.Ports;

public interface IDomainEventPublisher
{
    Task PublishVehicleSoldAsync(Guid saleId, Guid vehicleId, DateTime occurredAtUtc, CancellationToken ct = default);
}
