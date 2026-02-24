# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["NikeFranchiseManagement.sln", "./"]
COPY ["Services/Reporting/Reporting.API/Reporting.API.csproj", "Services/Reporting/Reporting.API/"]
COPY ["Services/Reporting/Reporting.Application/Reporting.Application.csproj", "Services/Reporting/Reporting.Application/"]
COPY ["Services/Reporting/Reporting.Domain/Reporting.Domain.csproj", "Services/Reporting/Reporting.Domain/"]
COPY ["Services/Reporting/Reporting.Infrastructure/Reporting.Infrastructure.csproj", "Services/Reporting/Reporting.Infrastructure/"]
COPY ["Shared/Shared.EventBus/Shared.EventBus.csproj", "Shared/Shared.EventBus/"]

RUN dotnet restore "Services/Reporting/Reporting.API/Reporting.API.csproj"

COPY . .
WORKDIR "/src/Services/Reporting/Reporting.API"
RUN dotnet build "Reporting.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Reporting.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .

HEALTHCHECK --interval=30s --timeout=10s --start-period=10s --retries=3 \
    CMD curl --fail http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "Reporting.API.dll"]
