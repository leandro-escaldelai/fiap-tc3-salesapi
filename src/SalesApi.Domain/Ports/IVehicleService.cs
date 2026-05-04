namespace SalesApi.Domain.Ports;

public interface IVehicleService
{
    Task<VehicleSnapshot?> GetByIdAsync(Guid vehicleId, CancellationToken ct = default);
}

public sealed record VehicleSnapshot(Guid Id, Guid IdProprietario, decimal Preco, bool Vendido);
