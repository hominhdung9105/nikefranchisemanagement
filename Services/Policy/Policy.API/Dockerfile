# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution file
COPY ["FranchiseSupplyChain.slnx", "./"]

# Copy all project files for restore
COPY ["Services/Policy/Policy.API/Policy.API.csproj", "Services/Policy/Policy.API/"]
COPY ["Services/Policy/Policy.Application/Policy.Application.csproj", "Services/Policy/Policy.Application/"]
COPY ["Services/Policy/Policy.Domain/Policy.Domain.csproj", "Services/Policy/Policy.Domain/"]
COPY ["Services/Policy/Policy.Infrastructure/Policy.Infrastructure.csproj", "Services/Policy/Policy.Infrastructure/"]
COPY ["Shared/Shared.EventBus/Shared.EventBus.csproj", "Shared/Shared.EventBus/"]

# Restore dependencies
RUN dotnet restore "Services/Policy/Policy.API/Policy.API.csproj"

# Copy all source code
COPY . .

# Build the project
WORKDIR "/src/Services/Policy/Policy.API"
RUN dotnet build "Policy.API.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "Policy.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .

HEALTHCHECK --interval=30s --timeout=10s --start-period=10s --retries=3 \
    CMD curl --fail http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "Policy.API.dll"]
