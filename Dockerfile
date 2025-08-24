# Use the official .NET 9 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

# Set the working directory
WORKDIR /app

# Copy the solution file and project files
COPY *.sln ./
COPY src/Core/NexusCore.Core/*.csproj ./src/Core/NexusCore.Core/
COPY src/Core/NexusCore.Domain/*.csproj ./src/Core/NexusCore.Domain/
COPY src/Core/NexusCore.Application/*.csproj ./src/Core/NexusCore.Application/
COPY src/Core/NexusCore.Utilities/*.csproj ./src/Core/NexusCore.Utilities/
COPY src/Infrastructure/NexusCore.Infrastructure/*.csproj ./src/Infrastructure/NexusCore.Infrastructure/
COPY src/NexusCore.Query/*.csproj ./src/NexusCore.Query/
COPY src/NexusCore.Dashboard.API/*.csproj ./src/NexusCore.Dashboard.API/
COPY Tests/NexusCore.Tests/*.csproj ./Tests/NexusCore.Tests/

# Restore dependencies
RUN dotnet restore

# Copy the entire source code
COPY . .

# Build the application
WORKDIR /app/src/NexusCore.Dashboard.API
RUN dotnet build -c Release --no-restore

# Publish the application
RUN dotnet publish -c Release --no-build -o /app/publish

# Use the official .NET 9 runtime image for the final stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime

# Set the working directory
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Copy the published application from the build stage
COPY --from=build /app/publish .

# Create a non-root user for security
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

# Expose the port the app runs on
EXPOSE 8080
EXPOSE 8081

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080;https://+:8081
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

# Set the entry point
ENTRYPOINT ["dotnet", "NexusCore.Dashboard.API.dll"]
