FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Services/Shift/Shift.API/Shift.API.csproj", "Services/Shift/Shift.API/"]
COPY ["Services/Shift/Shift.Application/Shift.Application.csproj", "Services/Shift/Shift.Application/"]
COPY ["Services/Shift/Shift.Domain/Shift.Domain.csproj", "Services/Shift/Shift.Domain/"]
COPY ["Services/Shift/Shift.Infrastructure/Shift.Infrastructure.csproj", "Services/Shift/Shift.Infrastructure/"]
COPY ["Shared/Shared.Common/Shared.Common.csproj", "Shared/Shared.Common/"]
RUN dotnet restore "Services/Shift/Shift.API/Shift.API.csproj"

COPY . .
WORKDIR "/src/Services/Shift/Shift.API"
RUN dotnet publish "Shift.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Shift.API.dll"]
