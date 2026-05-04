namespace SalesApi.Infrastructure.Http;

public sealed class VehicleApiSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 5;
}
