using SalesApi.Api.Auth;
using SalesApi.Api.Middlewares;
using SalesApi.Application.UseCases;
using SalesApi.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJwtBearerAuth(builder.Configuration);

builder.Services.AddScoped<StartSaleUseCase>();
builder.Services.AddScoped<CompleteSaleUseCase>();
builder.Services.AddScoped<CancelSaleUseCase>();
builder.Services.AddScoped<GetSaleUseCase>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

if (builder.Configuration.GetValue("Database:AutoCreate", true))
{
    try { await app.Services.EnsureDatabaseCreatedAsync(); }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Falha ao criar/migrar banco de dados de vendas.");
    }
}

app.Run();

public partial class Program { }
