FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Directory.Build.props ./
COPY src/SalesApi.Domain/SalesApi.Domain.csproj src/SalesApi.Domain/
COPY src/SalesApi.Application/SalesApi.Application.csproj src/SalesApi.Application/
COPY src/SalesApi.Infrastructure/SalesApi.Infrastructure.csproj src/SalesApi.Infrastructure/
COPY src/SalesApi.Api/SalesApi.Api.csproj src/SalesApi.Api/
RUN dotnet restore src/SalesApi.Api/SalesApi.Api.csproj

COPY src/ src/
RUN dotnet publish src/SalesApi.Api/SalesApi.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
RUN apt-get update \
 && apt-get install -y --no-install-recommends wget \
 && rm -rf /var/lib/apt/lists/*
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "SalesApi.Api.dll"]
