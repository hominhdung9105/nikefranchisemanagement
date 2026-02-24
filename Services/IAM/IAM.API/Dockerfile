# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution file
COPY ["NikeFranchiseManagement.sln", "./"]

# Copy all project files for restore
COPY ["Services/IAM/IAM.API/IAM.API.csproj", "Services/IAM/IAM.API/"]
COPY ["Services/IAM/IAM.Application/IAM.Application.csproj", "Services/IAM/IAM.Application/"]
COPY ["Services/IAM/IAM.Domain/IAM.Domain.csproj", "Services/IAM/IAM.Domain/"]
COPY ["Services/IAM/IAM.Infrastructure/IAM.Infrastructure.csproj", "Services/IAM/IAM.Infrastructure/"]
COPY ["Shared/Shared.EventBus/Shared.EventBus.csproj", "Shared/Shared.EventBus/"]

# Restore dependencies
RUN dotnet restore "Services/IAM/IAM.API/IAM.API.csproj"

# Copy all source code
COPY . .

# Build the project
WORKDIR "/src/Services/IAM/IAM.API"
RUN dotnet build "IAM.API.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "IAM.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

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

ENTRYPOINT ["dotnet", "IAM.API.dll"]
