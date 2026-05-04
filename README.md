# SalesApi

Microsserviço responsável pelo ciclo de vida das vendas: iniciar, concluir e cancelar. Consulta o VehicleApi de forma síncrona e publica o evento `VehicleSold` via RabbitMQ ao concluir.

## Stack

- ASP.NET Core (.NET 8, C#)
- PostgreSQL (via Entity Framework Core + Npgsql)
- RabbitMQ (publisher)
- HTTP client tipado para o VehicleApi
- JWT RS256 (validação via chave pública do UserApi)
- xUnit + Moq + FluentAssertions

## Arquitetura

Clean Architecture + Hexagonal:

```
src/
├── SalesApi.Domain         # Entidade Sale, SaleStatus, ports
├── SalesApi.Application    # UseCases (Start, Complete, Cancel, Get)
├── SalesApi.Infrastructure # EF Core, RabbitMQ publisher, HTTP VehicleApi
└── SalesApi.Api            # Controllers, DI, autenticação
tests/
├── SalesApi.Domain.Tests
└── SalesApi.Application.Tests
```

## Estados da Venda

`Iniciada` → `Concluida` ou `Cancelada`.

- **Iniciar**: comprador autenticado; veículo deve existir e não estar vendido; não pode existir outra venda iniciada para o mesmo veículo.
- **Concluir**: somente o proprietário do veículo. Publica `VehicleSold` no RabbitMQ.
- **Cancelar**: comprador ou proprietário, enquanto status = `Iniciada`.

## Endpoints

| Método | Rota | Auth | Descrição |
|---|---|---|---|
| POST | `/sales` | Bearer (comprador) | Inicia venda |
| POST | `/sales/{id}/complete` | Bearer (proprietário) | Conclui venda → publica evento |
| POST | `/sales/{id}/cancel` | Bearer (comprador ou proprietário) | Cancela venda |
| GET | `/sales/{id}` | Bearer | Detalhe da venda |
| GET | `/health` | — | Health check |
| GET | `/swagger` | — | UI de exploração |

## Mensageria

Publica em `vehicle.sold.exchange` (fanout, durable). Mensagem JSON: `{ vehicleId, saleId, occurredAtUtc }`. Mensagens são marcadas como persistentes.

## Como rodar localmente

### Em containers (recomendado)

A partir do diretório `infrastructure/`: `docker compose up -d --build`.

### Sem Docker

1. Suba PostgreSQL, RabbitMQ e o VehicleApi.
2. Configure `appsettings.json` (`ConnectionStrings:Postgres`, `VehicleApi:BaseUrl`).
3. `dotnet run --project src/SalesApi.Api` (a tabela `venda` é criada automaticamente no boot quando `Database:AutoCreate=true`).

## Inicialização do banco

`postgres-init/init.sql` cria a tabela e índices na primeira inicialização do container PostgreSQL. O EF Core também garante a criação no startup (idempotente) quando `Database:AutoCreate=true`.

## Testes

```bash
dotnet test
```

Cobertura unitária para Domain Models e UseCases.
