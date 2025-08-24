# PowerShell script to start SQL Server in Docker with proper configuration
# This ensures a consistent development environment

Write-Host "🐳 Starting SQL Server in Docker..." -ForegroundColor Yellow

# Check if Docker is running
try {
    docker version | Out-Null
    Write-Host "✅ Docker is running" -ForegroundColor Green
} catch {
    Write-Host "❌ Docker is not running. Please start Docker Desktop first." -ForegroundColor Red
    exit 1
}

# Stop and remove existing container if it exists
Write-Host "🧹 Cleaning up existing SQL Server container..." -ForegroundColor Cyan
docker stop nexuscore-sqlserver 2>$null
docker rm nexuscore-sqlserver 2>$null

# Start SQL Server container
Write-Host "🚀 Starting new SQL Server container..." -ForegroundColor Cyan
docker run -d `
    --name nexuscore-sqlserver `
    -e "ACCEPT_EULA=Y" `
    -e "SA_PASSWORD=Aboobeida123@@@" `
    -e "MSSQL_PID=Developer" `
    -p 1433:1433 `
    mcr.microsoft.com/mssql/server:2022-latest

# Wait for SQL Server to start
Write-Host "⏳ Waiting for SQL Server to start..." -ForegroundColor Cyan
Start-Sleep -Seconds 15

# Test connection
Write-Host "🔍 Testing SQL Server connection..." -ForegroundColor Cyan
$maxAttempts = 10
$attempt = 1

do {
    try {
        docker exec nexuscore-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "Aboobeida123@@@" -Q "SELECT 'SQL Server is ready!' AS Status"
        Write-Host "✅ SQL Server is ready!" -ForegroundColor Green
        $connected = $true
        break
    } catch {
        Write-Host "⏳ Attempt $attempt/$maxAttempts - SQL Server not ready yet..." -ForegroundColor Yellow
        Start-Sleep -Seconds 3
        $attempt++
    }
} while ($attempt -le $maxAttempts)

if (-not $connected) {
    Write-Host "❌ SQL Server failed to start properly" -ForegroundColor Red
    docker logs nexuscore-sqlserver
    exit 1
}

# Create NexusCore database if it doesn't exist
Write-Host "🗄️ Creating NexusCore database..." -ForegroundColor Cyan
docker exec nexuscore-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "Aboobeida123@@@" -Q "
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'NexusCore')
BEGIN
    CREATE DATABASE NexusCore
    PRINT 'NexusCore database created successfully'
END
ELSE
    PRINT 'NexusCore database already exists'"

Write-Host "✅ Docker SQL Server setup completed!" -ForegroundColor Green
Write-Host "📋 Connection Details:" -ForegroundColor White
Write-Host "   Server: localhost,1433" -ForegroundColor Gray
Write-Host "   Database: NexusCore" -ForegroundColor Gray
Write-Host "   Username: sa" -ForegroundColor Gray
Write-Host "   Password: Aboobeida123@@@" -ForegroundColor Gray

Write-Host "🔧 Update your appsettings.json to use:" -ForegroundColor Yellow
Write-Host '   "Server=localhost,1433;Database=NexusCore;User Id=sa;Password=Aboobeida123@@@;MultipleActiveResultSets=true;TrustServerCertificate=True;"' -ForegroundColor Gray
