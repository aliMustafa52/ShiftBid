FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app
EXPOSE 5000

# Copy csproj and restore dependencies
COPY IdentityService/IdentityService.csproj IdentityService/
WORKDIR /app/IdentityService
RUN dotnet restore

# Copy everything else and build the app
WORKDIR /app
COPY IdentityService/ IdentityService/
WORKDIR /app/IdentityService
RUN dotnet publish -c Release -o /app/out

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000
COPY --from=build /app/out .
ENTRYPOINT ["dotnet", "IdentityService.dll"]
