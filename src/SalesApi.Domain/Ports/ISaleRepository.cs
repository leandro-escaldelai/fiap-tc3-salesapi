using SalesApi.Domain.Entities;

namespace SalesApi.Domain.Ports;

public interface ISaleRepository
{
    Task<Sale?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Sale?> GetActiveByVehicleAsync(Guid vehicleId, CancellationToken ct = default);
    Task AddAsync(Sale sale, CancellationToken ct = default);
    Task UpdateAsync(Sale sale, CancellationToken ct = default);
}
