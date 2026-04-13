FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["PulseInventoryApi/PulseInventoryApi.csproj", "PulseInventoryApi/"]
RUN dotnet restore "PulseInventoryApi/PulseInventoryApi.csproj"
COPY . .
WORKDIR "/src/PulseInventoryApi"
RUN dotnet build "PulseInventoryApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PulseInventoryApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PulseInventoryApi.dll"]
