using SalesApi.Domain.Exceptions;

namespace SalesApi.Domain.Entities;

public sealed class Sale
{
    public Guid Id { get; private set; }
    public Guid IdComprador { get; private set; }
    public Guid IdVeiculo { get; private set; }
    public Guid IdProprietario { get; private set; }
    public DateTime Data { get; private set; }
    public decimal Proposta { get; private set; }
    public SaleStatus Status { get; private set; }

    private Sale() { }

    private Sale(Guid id, Guid idComprador, Guid idVeiculo, Guid idProprietario, DateTime data, decimal proposta, SaleStatus status)
    {
        Id = id;
        IdComprador = idComprador;
        IdVeiculo = idVeiculo;
        IdProprietario = idProprietario;
        Data = data;
        Proposta = proposta;
        Status = status;
    }

    public static Sale Iniciar(Guid idComprador, Guid idVeiculo, Guid idProprietario, decimal proposta, DateTime? dataUtc = null)
    {
        if (idComprador == Guid.Empty) throw new DomainException("Comprador é obrigatório.");
        if (idVeiculo == Guid.Empty) throw new DomainException("Veículo é obrigatório.");
        if (idProprietario == Guid.Empty) throw new DomainException("Proprietário do veículo é obrigatório.");
        if (idComprador == idProprietario) throw new DomainException("Comprador não pode ser o proprietário do veículo.");
        if (proposta <= 0) throw new DomainException("Proposta deve ser maior que zero.");

        var data = (dataUtc ?? DateTime.UtcNow);
        if (data.Kind == DateTimeKind.Unspecified)
            data = DateTime.SpecifyKind(data, DateTimeKind.Utc);
        return new Sale(Guid.NewGuid(), idComprador, idVeiculo, idProprietario, data.ToUniversalTime(), proposta, SaleStatus.Iniciada);
    }

    public static Sale Hydrate(Guid id, Guid idComprador, Guid idVeiculo, Guid idProprietario, DateTime data, decimal proposta, SaleStatus status)
    {
        if (id == Guid.Empty) throw new DomainException("Id inválido.");
        return new Sale(id, idComprador, idVeiculo, idProprietario, data, proposta, status);
    }

    public void Concluir(Guid idUsuario)
    {
        if (Status != SaleStatus.Iniciada)
            throw new DomainException("Apenas vendas iniciadas podem ser concluídas.");
        if (idUsuario != IdProprietario)
            throw new DomainException("Apenas o proprietário do veículo pode concluir a venda.");
        Status = SaleStatus.Concluida;
    }

    public void Cancelar(Guid idUsuario)
    {
        if (Status != SaleStatus.Iniciada)
            throw new DomainException("Apenas vendas iniciadas podem ser canceladas.");
        if (idUsuario != IdProprietario && idUsuario != IdComprador)
            throw new DomainException("Apenas o comprador ou o proprietário podem cancelar a venda.");
        Status = SaleStatus.Cancelada;
    }
}
