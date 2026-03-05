# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution file
COPY ["FranchiseSupplyChain.slnx", "./"]

# Copy all project files for restore
COPY ["Services/Franchise/Franchise.API/Franchise.API.csproj", "Services/Franchise/Franchise.API/"]
COPY ["Services/Franchise/Franchise.Application/Franchise.Application.csproj", "Services/Franchise/Franchise.Application/"]
COPY ["Services/Franchise/Franchise.Domain/Franchise.Domain.csproj", "Services/Franchise/Franchise.Domain/"]
COPY ["Services/Franchise/Franchise.Infrastructure/Franchise.Infrastructure.csproj", "Services/Franchise/Franchise.Infrastructure/"]
COPY ["Shared/Shared.EventBus/Shared.EventBus.csproj", "Shared/Shared.EventBus/"]

# Restore dependencies
RUN dotnet restore "Services/Franchise/Franchise.API/Franchise.API.csproj"

# Copy all source code
COPY . .

# Build the project
WORKDIR "/src/Services/Franchise/Franchise.API"
RUN dotnet build "Franchise.API.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "Franchise.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .

HEALTHCHECK --interval=30s --timeout=10s --start-period=10s --retries=3 \
    CMD curl --fail http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "Franchise.API.dll"]
