# NexusCore API Dockerfile
# Multi-stage build for production optimization

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["NexusCore.sln", "./"]
COPY ["src/Core/NexusCore.Core/NexusCore.Core.csproj", "src/Core/NexusCore.Core/"]
COPY ["src/Core/NexusCore.Domain/NexusCore.Domain.csproj", "src/Core/NexusCore.Domain/"]
COPY ["src/Core/NexusCore.Application/NexusCore.Application.csproj", "src/Core/NexusCore.Application/"]
COPY ["src/Core/NexusCore.Utilities/NexusCore.Utilities.csproj", "src/Core/NexusCore.Utilities/"]
COPY ["src/Infrastructure/NexusCore.Infrastructure/NexusCore.Infrastructure.csproj", "src/Infrastructure/NexusCore.Infrastructure/"]
COPY ["src/NexusCore.Query/NexusCore.Query.csproj", "src/NexusCore.Query/"]
COPY ["src/NexusCore.Dashboard.API/NexusCore.Dashboard.API.csproj", "src/NexusCore.Dashboard.API/"]

# Restore dependencies
RUN dotnet restore "src/NexusCore.Dashboard.API/NexusCore.Dashboard.API.csproj"

# Copy source code
COPY . .

# Build the application
WORKDIR "/src/src/NexusCore.Dashboard.API"
RUN dotnet build "NexusCore.Dashboard.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "NexusCore.Dashboard.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Copy published application
COPY --from=publish /app/publish .

# Create non-root user for security
RUN groupadd -r appuser && useradd -r -g appuser appuser
RUN chown -R appuser:appuser /app
USER appuser

# Expose port
EXPOSE 5000

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=60s --retries=3 \
    CMD curl -f http://localhost:5000/health || exit 1

# Entry point
ENTRYPOINT ["dotnet", "NexusCore.Dashboard.API.dll"]

