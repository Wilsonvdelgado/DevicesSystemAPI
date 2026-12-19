
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy solution
COPY DevicesSystem.slnx ./

# Copy project files
COPY src/DevicesSystem.Api/DevicesSystem.Api.csproj src/DevicesSystem.Api/
COPY src/DevicesSystem.Application/DevicesSystem.Application.csproj src/DevicesSystem.Application/
COPY src/DevicesSystem.Domain/DevicesSystem.Domain.csproj src/DevicesSystem.Domain/
COPY src/DevicesSystem.Exception/DevicesSystem.Exception.csproj src/DevicesSystem.Exception/
COPY src/DevicesSystem.Infrastructure/DevicesSystem.Infrastructure.csproj src/DevicesSystem.Infrastructure/

# Restore dependencies
RUN dotnet restore src/DevicesSystem.Api/DevicesSystem.Api.csproj

# Copy source code
COPY . .

# Publish API
RUN dotnet publish src/DevicesSystem.Api/DevicesSystem.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "DevicesSystem.Api.dll"]
