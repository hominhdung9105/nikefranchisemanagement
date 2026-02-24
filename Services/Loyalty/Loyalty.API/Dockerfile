# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["NikeFranchiseManagement.sln", "./"]
COPY ["Services/Loyalty/Loyalty.API/Loyalty.API.csproj", "Services/Loyalty/Loyalty.API/"]
COPY ["Services/Loyalty/Loyalty.Application/Loyalty.Application.csproj", "Services/Loyalty/Loyalty.Application/"]
COPY ["Services/Loyalty/Loyalty.Domain/Loyalty.Domain.csproj", "Services/Loyalty/Loyalty.Domain/"]
COPY ["Services/Loyalty/Loyalty.Infrastructure/Loyalty.Infrastructure.csproj", "Services/Loyalty/Loyalty.Infrastructure/"]
COPY ["Shared/Shared.EventBus/Shared.EventBus.csproj", "Shared/Shared.EventBus/"]

RUN dotnet restore "Services/Loyalty/Loyalty.API/Loyalty.API.csproj"

COPY . .
WORKDIR "/src/Services/Loyalty/Loyalty.API"
RUN dotnet build "Loyalty.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Loyalty.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .

HEALTHCHECK --interval=30s --timeout=10s --start-period=10s --retries=3 \
    CMD curl --fail http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "Loyalty.API.dll"]
