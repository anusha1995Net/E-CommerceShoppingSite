FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy shared messages project
COPY ["Shared/ShoppingSite.Shared.Messages/ShoppingSite.Shared.Messages.csproj", "Shared/ShoppingSite.Shared.Messages/"]

# Copy inventory service project
COPY ["InventoryService/InventoryService.csproj", "InventoryService/"]

# Restore dependencies
RUN dotnet restore "InventoryService/InventoryService.csproj"

# Copy all source files
COPY . .

# Build the project
WORKDIR "/src/InventoryService"
RUN dotnet build "InventoryService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "InventoryService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "InventoryService.dll"]
