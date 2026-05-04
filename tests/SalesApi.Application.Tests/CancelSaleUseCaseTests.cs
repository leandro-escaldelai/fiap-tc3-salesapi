using FluentAssertions;
using Moq;
using SalesApi.Application.Exceptions;
using SalesApi.Application.UseCases;
using SalesApi.Domain.Entities;
using SalesApi.Domain.Ports;

namespace SalesApi.Application.Tests;

public class CancelSaleUseCaseTests
{
    [Fact]
    public async Task Deve_Cancelar_QuandoCompradorSolicita()
    {
        var buyer = Guid.NewGuid();
        var sale = Sale.Iniciar(buyer, Guid.NewGuid(), Guid.NewGuid(), 50000m);
        var repo = new Mock<ISaleRepository>();
        repo.Setup(r => r.GetByIdAsync(sale.Id, It.IsAny<CancellationToken>())).ReturnsAsync(sale);
        var sut = new CancelSaleUseCase(repo.Object);

        var resp = await sut.ExecuteAsync(buyer, sale.Id);

        resp.Status.Should().Be(SaleStatus.Cancelada.ToString());
    }

    [Fact]
    public async Task Deve_LancarNotFound_QuandoVendaInexistente()
    {
        var repo = new Mock<ISaleRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Sale?)null);
        var sut = new CancelSaleUseCase(repo.Object);

        var act = () => sut.ExecuteAsync(Guid.NewGuid(), Guid.NewGuid());
        await act.Should().ThrowAsync<NotFoundException>();
    }
}
