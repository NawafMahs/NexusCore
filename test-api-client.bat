@echo off
echo Starting NexusCore API...
start cmd /k "dotnet run --project NexusCore.Dashboard.API/NexusCore.Dashboard.API.csproj --urls=https://localhost:5001"

echo Waiting for API to start...
timeout /t 10 >nul

echo Starting Go Machine Client (HTTP)...
start cmd /k "go run machine-client-http.go"

echo Both services are running. Close the windows to stop.
echo.
echo Note: Before testing, make sure:
echo 1. You have a machine with SerialNumber "machine-001" in the database
echo 2. The machine has sensors configured
echo 3. The database connection string in appsettings.json is correct