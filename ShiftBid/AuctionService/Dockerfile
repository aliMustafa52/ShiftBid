FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /app
EXPOSE 80

# Copy csproj and restore dependencies
COPY AuctionService.csproj .
RUN dotnet restore

# Copy everything else and build the app
COPY . .
RUN dotnet publish -c Release -o /app/out

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview
WORKDIR /app
COPY --from=build /app/out .
ENTRYPOINT ["dotnet", "AuctionService.dll"]
