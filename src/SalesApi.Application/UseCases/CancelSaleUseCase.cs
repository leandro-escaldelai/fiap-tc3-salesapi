using SalesApi.Application.DTOs;
using SalesApi.Application.Exceptions;
using SalesApi.Domain.Ports;

namespace SalesApi.Application.UseCases;

public sealed class CancelSaleUseCase
{
    private readonly ISaleRepository _repository;

    public CancelSaleUseCase(ISaleRepository repository)
    {
        _repository = repository;
    }

    public async Task<SaleResponse> ExecuteAsync(Guid idUsuario, Guid saleId, CancellationToken ct = default)
    {
        var sale = await _repository.GetByIdAsync(saleId, ct)
            ?? throw new NotFoundException("Venda não encontrada.");

        sale.Cancelar(idUsuario);
        await _repository.UpdateAsync(sale, ct);
        return SaleMapper.Map(sale);
    }
}
