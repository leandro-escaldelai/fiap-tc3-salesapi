using Microsoft.EntityFrameworkCore;
using SalesApi.Domain.Entities;
using SalesApi.Domain.Ports;

namespace SalesApi.Infrastructure.Persistence;

public sealed class EfSaleRepository : ISaleRepository
{
    private readonly SalesDbContext _context;

    public EfSaleRepository(SalesDbContext context)
    {
        _context = context;
    }

    public async Task<Sale?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Sales.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<Sale?> GetActiveByVehicleAsync(Guid vehicleId, CancellationToken ct = default)
    {
        return await _context.Sales.AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdVeiculo == vehicleId && x.Status == SaleStatus.Iniciada, ct);
    }

    public async Task AddAsync(Sale sale, CancellationToken ct = default)
    {
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync(ct);
        _context.Entry(sale).State = EntityState.Detached;
    }

    public async Task UpdateAsync(Sale sale, CancellationToken ct = default)
    {
        _context.Sales.Update(sale);
        await _context.SaveChangesAsync(ct);
        _context.Entry(sale).State = EntityState.Detached;
    }
}
