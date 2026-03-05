# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution file
COPY ["FranchiseSupplyChain.slnx", "./"]

# Copy all project files for restore
COPY ["Services/PurchaseOrder/PurchaseOrder.API/PurchaseOrder.API.csproj", "Services/PurchaseOrder/PurchaseOrder.API/"]
COPY ["Services/PurchaseOrder/PurchaseOrder.Application/PurchaseOrder.Application.csproj", "Services/PurchaseOrder/PurchaseOrder.Application/"]
COPY ["Services/PurchaseOrder/PurchaseOrder.Domain/PurchaseOrder.Domain.csproj", "Services/PurchaseOrder/PurchaseOrder.Domain/"]
COPY ["Services/PurchaseOrder/PurchaseOrder.Infrastructure/PurchaseOrder.Infrastructure.csproj", "Services/PurchaseOrder/PurchaseOrder.Infrastructure/"]
COPY ["Shared/Shared.EventBus/Shared.EventBus.csproj", "Shared/Shared.EventBus/"]

# Restore dependencies
RUN dotnet restore "Services/PurchaseOrder/PurchaseOrder.API/PurchaseOrder.API.csproj"

# Copy all source code
COPY . .

# Build the project
WORKDIR "/src/Services/PurchaseOrder/PurchaseOrder.API"
RUN dotnet build "PurchaseOrder.API.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "PurchaseOrder.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .

HEALTHCHECK --interval=30s --timeout=10s --start-period=10s --retries=3 \
    CMD curl --fail http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "PurchaseOrder.API.dll"]
