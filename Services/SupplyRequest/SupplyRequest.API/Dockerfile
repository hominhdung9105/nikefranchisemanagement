# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["NikeFranchiseManagement.sln", "./"]
COPY ["Services/SupplyRequest/SupplyRequest.API/SupplyRequest.API.csproj", "Services/SupplyRequest/SupplyRequest.API/"]
COPY ["Services/SupplyRequest/SupplyRequest.Application/SupplyRequest.Application.csproj", "Services/SupplyRequest/SupplyRequest.Application/"]
COPY ["Services/SupplyRequest/SupplyRequest.Domain/SupplyRequest.Domain.csproj", "Services/SupplyRequest/SupplyRequest.Domain/"]
COPY ["Services/SupplyRequest/SupplyRequest.Infrastructure/SupplyRequest.Infrastructure.csproj", "Services/SupplyRequest/SupplyRequest.Infrastructure/"]
COPY ["Shared/Shared.EventBus/Shared.EventBus.csproj", "Shared/Shared.EventBus/"]

RUN dotnet restore "Services/SupplyRequest/SupplyRequest.API/SupplyRequest.API.csproj"

COPY . .
WORKDIR "/src/Services/SupplyRequest/SupplyRequest.API"
RUN dotnet build "SupplyRequest.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SupplyRequest.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .

HEALTHCHECK --interval=30s --timeout=10s --start-period=10s --retries=3 \
    CMD curl --fail http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "SupplyRequest.API.dll"]
