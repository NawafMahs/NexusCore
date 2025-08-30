Write-Host "Starting NexusCore API with environment variables..." -ForegroundColor Green

# Set RabbitMQ environment variables
$env:RABBITMQ_ENABLED = "true"
$env:RABBITMQ_HOST = "localhost"
$env:RABBITMQ_HOSTNAME = "localhost"  
$env:RABBITMQ_PORT = "5672"
$env:RABBITMQ_USERNAME = "guest"
$env:RABBITMQ_USER = "guest"
$env:RABBITMQ_PASSWORD = "guest"
$env:RABBITMQ_PASS = "guest"
$env:RABBITMQ_VHOST = "/"

# Set connection string
$env:NEXUSCORE_CONNECTION_STRING = "Server=localhost,1433;Database=NexusCore;User Id=sa;Password=Aboobeida123@@@;MultipleActiveResultSets=true;TrustServerCertificate=True;"

Write-Host "Environment variables set:" -ForegroundColor Cyan
Write-Host "RABBITMQ_ENABLED = $env:RABBITMQ_ENABLED"
Write-Host "RABBITMQ_HOST = $env:RABBITMQ_HOST"
Write-Host "RABBITMQ_PORT = $env:RABBITMQ_PORT"
Write-Host "RABBITMQ_USERNAME = $env:RABBITMQ_USERNAME"

# Build the project
Write-Host "`nBuilding project..." -ForegroundColor Yellow
dotnet build src/NexusCore.Dashboard.API/NexusCore.Dashboard.API.csproj

if ($LASTEXITCODE -eq 0) {
    Write-Host "Build successful. Starting API..." -ForegroundColor Green
    
    # Start the API
    Set-Location src/NexusCore.Dashboard.API
    dotnet run --no-build
} else {
    Write-Host "Build failed!" -ForegroundColor Red
}