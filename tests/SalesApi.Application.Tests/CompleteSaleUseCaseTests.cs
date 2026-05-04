using FluentAssertions;
using Moq;
using SalesApi.Application.Exceptions;
using SalesApi.Application.UseCases;
using SalesApi.Domain.Entities;
using SalesApi.Domain.Ports;

namespace SalesApi.Application.Tests;

public class CompleteSaleUseCaseTests
{
    [Fact]
    public async Task Deve_ConcluirEPropagar_QuandoUsuarioEhProprietario()
    {
        var owner = Guid.NewGuid();
        var sale = Sale.Iniciar(Guid.NewGuid(), Guid.NewGuid(), owner, 50000m);
        var repo = new Mock<ISaleRepository>();
        repo.Setup(r => r.GetByIdAsync(sale.Id, It.IsAny<CancellationToken>())).ReturnsAsync(sale);
        var publisher = new Mock<IDomainEventPublisher>();
        var sut = new CompleteSaleUseCase(repo.Object, publisher.Object);

        var resp = await sut.ExecuteAsync(owner, sale.Id);

        resp.Status.Should().Be(SaleStatus.Concluida.ToString());
        publisher.Verify(p => p.PublishVehicleSoldAsync(sale.Id, sale.IdVeiculo, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Deve_LancarNotFound_QuandoVendaNaoExiste()
    {
        var repo = new Mock<ISaleRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Sale?)null);
        var sut = new CompleteSaleUseCase(repo.Object, Mock.Of<IDomainEventPublisher>());

        var act = () => sut.ExecuteAsync(Guid.NewGuid(), Guid.NewGuid());
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Nao_DevePropagar_QuandoUsuarioNaoEhProprietario()
    {
        var sale = Sale.Iniciar(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 50000m);
        var repo = new Mock<ISaleRepository>();
        repo.Setup(r => r.GetByIdAsync(sale.Id, It.IsAny<CancellationToken>())).ReturnsAsync(sale);
        var publisher = new Mock<IDomainEventPublisher>();
        var sut = new CompleteSaleUseCase(repo.Object, publisher.Object);

        var act = () => sut.ExecuteAsync(Guid.NewGuid(), sale.Id);
        await act.Should().ThrowAsync<Domain.Exceptions.DomainException>();
        publisher.Verify(p => p.PublishVehicleSoldAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
