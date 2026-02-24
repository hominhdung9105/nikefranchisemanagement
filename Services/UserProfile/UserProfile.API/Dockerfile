# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["NikeFranchiseManagement.sln", "./"]
COPY ["Services/UserProfile/UserProfile.API/UserProfile.API.csproj", "Services/UserProfile/UserProfile.API/"]
COPY ["Services/UserProfile/UserProfile.Application/UserProfile.Application.csproj", "Services/UserProfile/UserProfile.Application/"]
COPY ["Services/UserProfile/UserProfile.Domain/UserProfile.Domain.csproj", "Services/UserProfile/UserProfile.Domain/"]
COPY ["Services/UserProfile/UserProfile.Infrastructure/UserProfile.Infrastructure.csproj", "Services/UserProfile/UserProfile.Infrastructure/"]
COPY ["Shared/Shared.EventBus/Shared.EventBus.csproj", "Shared/Shared.EventBus/"]

RUN dotnet restore "Services/UserProfile/UserProfile.API/UserProfile.API.csproj"

COPY . .
WORKDIR "/src/Services/UserProfile/UserProfile.API"
RUN dotnet build "UserProfile.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "UserProfile.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .

HEALTHCHECK --interval=30s --timeout=10s --start-period=10s --retries=3 \
    CMD curl --fail http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "UserProfile.API.dll"]
