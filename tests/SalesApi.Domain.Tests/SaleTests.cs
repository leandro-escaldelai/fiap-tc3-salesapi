using FluentAssertions;
using SalesApi.Domain.Entities;
using SalesApi.Domain.Exceptions;

namespace SalesApi.Domain.Tests;

public class SaleTests
{
    [Fact]
    public void Iniciar_DeveCriarVendaIniciada_QuandoDadosValidos()
    {
        var comprador = Guid.NewGuid();
        var veiculo = Guid.NewGuid();
        var proprietario = Guid.NewGuid();

        var sale = Sale.Iniciar(comprador, veiculo, proprietario, 50000m);

        sale.Status.Should().Be(SaleStatus.Iniciada);
        sale.IdComprador.Should().Be(comprador);
        sale.IdVeiculo.Should().Be(veiculo);
        sale.IdProprietario.Should().Be(proprietario);
        sale.Proposta.Should().Be(50000m);
    }

    [Fact]
    public void Iniciar_DeveLancar_QuandoCompradorEhProprietario()
    {
        var u = Guid.NewGuid();
        var act = () => Sale.Iniciar(u, Guid.NewGuid(), u, 50000m);
        act.Should().Throw<DomainException>().WithMessage("*proprietário*");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Iniciar_DeveLancar_QuandoPropostaInvalida(decimal proposta)
    {
        var act = () => Sale.Iniciar(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), proposta);
        act.Should().Throw<DomainException>().WithMessage("*Proposta*");
    }

    [Fact]
    public void Concluir_DeveAlterarStatus_QuandoUsuarioEhProprietario()
    {
        var proprietario = Guid.NewGuid();
        var sale = Sale.Iniciar(Guid.NewGuid(), Guid.NewGuid(), proprietario, 50000m);
        sale.Concluir(proprietario);
        sale.Status.Should().Be(SaleStatus.Concluida);
    }

    [Fact]
    public void Concluir_DeveLancar_QuandoUsuarioNaoEhProprietario()
    {
        var sale = Sale.Iniciar(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 50000m);
        var act = () => sale.Concluir(Guid.NewGuid());
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Concluir_DeveLancar_QuandoVendaJaConcluida()
    {
        var proprietario = Guid.NewGuid();
        var sale = Sale.Iniciar(Guid.NewGuid(), Guid.NewGuid(), proprietario, 50000m);
        sale.Concluir(proprietario);
        var act = () => sale.Concluir(proprietario);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Cancelar_DevePermitir_PorComprador()
    {
        var comprador = Guid.NewGuid();
        var sale = Sale.Iniciar(comprador, Guid.NewGuid(), Guid.NewGuid(), 50000m);
        sale.Cancelar(comprador);
        sale.Status.Should().Be(SaleStatus.Cancelada);
    }

    [Fact]
    public void Cancelar_DevePermitir_PorProprietario()
    {
        var proprietario = Guid.NewGuid();
        var sale = Sale.Iniciar(Guid.NewGuid(), Guid.NewGuid(), proprietario, 50000m);
        sale.Cancelar(proprietario);
        sale.Status.Should().Be(SaleStatus.Cancelada);
    }

    [Fact]
    public void Cancelar_DeveLancar_QuandoUsuarioSemRelacao()
    {
        var sale = Sale.Iniciar(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 50000m);
        var act = () => sale.Cancelar(Guid.NewGuid());
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Cancelar_DeveLancar_QuandoVendaConcluida()
    {
        var proprietario = Guid.NewGuid();
        var sale = Sale.Iniciar(Guid.NewGuid(), Guid.NewGuid(), proprietario, 50000m);
        sale.Concluir(proprietario);
        var act = () => sale.Cancelar(proprietario);
        act.Should().Throw<DomainException>();
    }
}
