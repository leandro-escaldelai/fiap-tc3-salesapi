using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using SalesApi.Domain.Ports;

namespace SalesApi.Infrastructure.Http;

public sealed class HttpVehicleService : IVehicleService
{
    private readonly HttpClient _client;
    private readonly ILogger<HttpVehicleService> _logger;

    public HttpVehicleService(HttpClient client, ILogger<HttpVehicleService> logger)
    {
        _client = client;
        _logger = logger;
    }

    private sealed record VehicleResponse(Guid Id, Guid IdProprietario, decimal Preco, bool Vendido);

    public async Task<VehicleSnapshot?> GetByIdAsync(Guid vehicleId, CancellationToken ct = default)
    {
        try
        {
            using var response = await _client.GetAsync($"vehicles/{vehicleId}", ct);
            if (response.StatusCode == HttpStatusCode.NotFound) return null;
            response.EnsureSuccessStatusCode();
            await using var stream = await response.Content.ReadAsStreamAsync(ct);
            var dto = await JsonSerializer.DeserializeAsync<VehicleResponse>(stream,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, ct);
            return dto is null ? null : new VehicleSnapshot(dto.Id, dto.IdProprietario, dto.Preco, dto.Vendido);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Falha ao consultar VehicleApi para o veículo {VehicleId}", vehicleId);
            throw new InvalidOperationException("VehicleApi indisponível.", ex);
        }
    }
}
