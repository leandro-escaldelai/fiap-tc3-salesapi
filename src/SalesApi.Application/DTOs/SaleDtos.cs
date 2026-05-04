using SalesApi.Domain.Entities;

namespace SalesApi.Application.DTOs;

public sealed record StartSaleRequest(Guid IdVeiculo, decimal Proposta);

public sealed record SaleResponse(
    Guid Id,
    Guid IdComprador,
    Guid IdVeiculo,
    Guid IdProprietario,
    DateTime Data,
    decimal Proposta,
    string Status);

public static class SaleMapper
{
    public static SaleResponse Map(Sale s) =>
        new(s.Id, s.IdComprador, s.IdVeiculo, s.IdProprietario, s.Data, s.Proposta, s.Status.ToString());
}
