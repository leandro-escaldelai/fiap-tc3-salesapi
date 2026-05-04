using SalesApi.Application.DTOs;
using SalesApi.Application.Exceptions;
using SalesApi.Domain.Ports;

namespace SalesApi.Application.UseCases;

public sealed class GetSaleUseCase
{
    private readonly ISaleRepository _repository;

    public GetSaleUseCase(ISaleRepository repository)
    {
        _repository = repository;
    }

    public async Task<SaleResponse> ExecuteAsync(Guid id, CancellationToken ct = default)
    {
        var sale = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Venda não encontrada.");
        return SaleMapper.Map(sale);
    }
}
