using SalesApi.Application.DTOs;
using SalesApi.Application.Exceptions;
using SalesApi.Domain.Ports;

namespace SalesApi.Application.UseCases;

public sealed class CompleteSaleUseCase
{
    private readonly ISaleRepository _repository;
    private readonly IDomainEventPublisher _publisher;

    public CompleteSaleUseCase(ISaleRepository repository, IDomainEventPublisher publisher)
    {
        _repository = repository;
        _publisher = publisher;
    }

    public async Task<SaleResponse> ExecuteAsync(Guid idUsuario, Guid saleId, CancellationToken ct = default)
    {
        var sale = await _repository.GetByIdAsync(saleId, ct)
            ?? throw new NotFoundException("Venda não encontrada.");

        sale.Concluir(idUsuario);
        await _repository.UpdateAsync(sale, ct);
        await _publisher.PublishVehicleSoldAsync(sale.Id, sale.IdVeiculo, DateTime.UtcNow, ct);
        return SaleMapper.Map(sale);
    }
}
