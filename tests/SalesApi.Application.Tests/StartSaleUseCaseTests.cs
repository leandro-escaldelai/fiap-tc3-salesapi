using FluentAssertions;
using Moq;
using SalesApi.Application.DTOs;
using SalesApi.Application.Exceptions;
using SalesApi.Application.UseCases;
using SalesApi.Domain.Entities;
using SalesApi.Domain.Ports;

namespace SalesApi.Application.Tests;

public class StartSaleUseCaseTests
{
    [Fact]
    public async Task Deve_IniciarVenda_QuandoVeiculoDisponivel()
    {
        var buyer = Guid.NewGuid();
        var owner = Guid.NewGuid();
        var vehicleId = Guid.NewGuid();
        var saleRepo = new Mock<ISaleRepository>();
        var vehicleService = new Mock<IVehicleService>();
        vehicleService.Setup(v => v.GetByIdAsync(vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new VehicleSnapshot(vehicleId, owner, 80000m, false));
        var sut = new StartSaleUseCase(saleRepo.Object, vehicleService.Object);

        var resp = await sut.ExecuteAsync(buyer, new StartSaleRequest(vehicleId, 75000m));

        resp.Status.Should().Be(SaleStatus.Iniciada.ToString());
        resp.IdComprador.Should().Be(buyer);
        resp.IdProprietario.Should().Be(owner);
        saleRepo.Verify(r => r.AddAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Deve_LancarNotFound_QuandoVeiculoInexistente()
    {
        var saleRepo = new Mock<ISaleRepository>();
        var vehicleService = new Mock<IVehicleService>();
        vehicleService.Setup(v => v.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((VehicleSnapshot?)null);
        var sut = new StartSaleUseCase(saleRepo.Object, vehicleService.Object);

        var act = () => sut.ExecuteAsync(Guid.NewGuid(), new StartSaleRequest(Guid.NewGuid(), 1000m));
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Deve_LancarConflict_QuandoVeiculoJaVendido()
    {
        var vehicleId = Guid.NewGuid();
        var vehicleService = new Mock<IVehicleService>();
        vehicleService.Setup(v => v.GetByIdAsync(vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new VehicleSnapshot(vehicleId, Guid.NewGuid(), 80000m, true));
        var sut = new StartSaleUseCase(Mock.Of<ISaleRepository>(), vehicleService.Object);

        var act = () => sut.ExecuteAsync(Guid.NewGuid(), new StartSaleRequest(vehicleId, 75000m));
        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Deve_LancarConflict_QuandoJaExisteVendaIniciada()
    {
        var vehicleId = Guid.NewGuid();
        var owner = Guid.NewGuid();
        var saleRepo = new Mock<ISaleRepository>();
        saleRepo.Setup(r => r.GetActiveByVehicleAsync(vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Sale.Iniciar(Guid.NewGuid(), vehicleId, owner, 50000m));
        var vehicleService = new Mock<IVehicleService>();
        vehicleService.Setup(v => v.GetByIdAsync(vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new VehicleSnapshot(vehicleId, owner, 80000m, false));
        var sut = new StartSaleUseCase(saleRepo.Object, vehicleService.Object);

        var act = () => sut.ExecuteAsync(Guid.NewGuid(), new StartSaleRequest(vehicleId, 75000m));
        await act.Should().ThrowAsync<ConflictException>();
    }
}
