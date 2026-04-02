# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["FranchiseSupplyChain.slnx", "./"]
COPY ["Services/Mail/Mail.API/Mail.API.csproj", "Services/Mail/Mail.API/"]
COPY ["Services/Mail/Mail.Application/Mail.Application.csproj", "Services/Mail/Mail.Application/"]
COPY ["Services/Mail/Mail.Domain/Mail.Domain.csproj", "Services/Mail/Mail.Domain/"]
COPY ["Services/Mail/Mail.Infrastructure/Mail.Infrastructure.csproj", "Services/Mail/Mail.Infrastructure/"]
COPY ["Shared/Shared.Common/Shared.Common.csproj", "Shared/Shared.Common/"]
COPY ["Shared/Shared.EventBus/Shared.EventBus.csproj", "Shared/Shared.EventBus/"]
COPY ["Shared/Shared.IntegrationEvents/Shared.IntegrationEvents.csproj", "Shared/Shared.IntegrationEvents/"]

RUN dotnet restore "Services/Mail/Mail.API/Mail.API.csproj"

COPY . .
WORKDIR "/src/Services/Mail/Mail.API"
RUN dotnet build "Mail.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Mail.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .

HEALTHCHECK --interval=30s --timeout=10s --start-period=10s --retries=3 \
    CMD curl --fail http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "Mail.API.dll"]
