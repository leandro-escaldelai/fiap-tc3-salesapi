using SalesApi.Application.DTOs;
using SalesApi.Application.Exceptions;
using SalesApi.Domain.Entities;
using SalesApi.Domain.Ports;

namespace SalesApi.Application.UseCases;

public sealed class StartSaleUseCase
{
    private readonly ISaleRepository _saleRepository;
    private readonly IVehicleService _vehicleService;

    public StartSaleUseCase(ISaleRepository saleRepository, IVehicleService vehicleService)
    {
        _saleRepository = saleRepository;
        _vehicleService = vehicleService;
    }

    public async Task<SaleResponse> ExecuteAsync(Guid idComprador, StartSaleRequest request, CancellationToken ct = default)
    {
        var vehicle = await _vehicleService.GetByIdAsync(request.IdVeiculo, ct)
            ?? throw new NotFoundException("Veículo não encontrado.");

        if (vehicle.Vendido)
            throw new ConflictException("Veículo não está disponível para compra.");

        var venda = await _saleRepository.GetActiveByVehicleAsync(request.IdVeiculo, ct);
        if (venda is not null)
            throw new ConflictException("Já existe uma venda iniciada para este veículo.");

        var sale = Sale.Iniciar(idComprador, vehicle.Id, vehicle.IdProprietario, request.Proposta);
        await _saleRepository.AddAsync(sale, ct);
        return SaleMapper.Map(sale);
    }
}
